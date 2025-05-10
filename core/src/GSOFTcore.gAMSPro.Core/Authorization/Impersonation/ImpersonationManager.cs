using Abp.Runtime.Caching;
using Abp.Runtime.Security;
using Abp.Runtime.Session;
using Abp.UI;
using GSOFTcore.gAMSPro.Authorization.Users;
using GSOFTcore.gAMSPro.Identity;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Globalization;
using System.Security.Claims;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Authorization.Impersonation
{
    public class ImpersonationManager : gAMSProDomainServiceBase, IImpersonationManager
    {
        public IAbpSession AbpSession { get; set; }

        private readonly ICacheManager _cacheManager;
        private readonly IMemoryCache memoryCache;
		private readonly UserManager _userManager;
        private readonly UserClaimsPrincipalFactory _principalFactory;
		private readonly SignInManager _signInManager;

		public ImpersonationManager(
            ICacheManager cacheManager,
			IMemoryCache memoryCache,
			UserManager userManager,
			SignInManager signInManager,

			UserClaimsPrincipalFactory principalFactory)
        {
            _cacheManager = cacheManager;
            _userManager = userManager;
            _principalFactory = principalFactory;
			_signInManager = signInManager;

			AbpSession = NullAbpSession.Instance;
        }

        public async Task<UserAndIdentity> GetImpersonatedUserAndIdentity(string impersonationToken)
        {
            var cacheItem = await _cacheManager.GetImpersonationCache().GetOrDefaultAsync(impersonationToken);
            if (cacheItem == null)
            {
                throw new UserFriendlyException(L("ImpersonationTokenErrorMessage"));
            }

            CheckCurrentTenant(cacheItem.TargetTenantId);

	

			//Get the user from tenant
			var user = cacheItem.User;

			if (user == null)
			{
				user = await _userManager.FindByIdAsync(cacheItem.TargetUserId.ToString());
			}

			//user = await _userManager.FindByIdAsync(cacheItem.TargetUserId.ToString());
			//var identity = (ClaimsIdentity)(await _principalFactory.CreateAsync(user)).Identity;





			//Create identity


			//if (!cacheItem.IsBackToImpersonator)
			//{
			//    //Add claims for audit logging
			//    if (cacheItem.ImpersonatorTenantId.HasValue)
			//    {
			//        identity.AddClaim(new Claim(AbpClaimTypes.ImpersonatorTenantId, cacheItem.ImpersonatorTenantId.Value.ToString(CultureInfo.InvariantCulture)));
			//    }

			//    identity.AddClaim(new Claim(AbpClaimTypes.ImpersonatorUserId, cacheItem.ImpersonatorUserId.ToString(CultureInfo.InvariantCulture)));
			//}

			//Remove the cache item to prevent re-use
			await _cacheManager.GetImpersonationCache().RemoveAsync(impersonationToken);

            var result = new UserAndIdentity(user, new ClaimsIdentity());

			result.JwtToken = cacheItem.JwtToken;

			return result;
        }

        public Task<string> GetImpersonationToken(User user, int? tenantId, string jwtToken)
        {
            //if (AbpSession.ImpersonatorUserId.HasValue)
            //{
            //    throw new UserFriendlyException(L("CascadeImpersonationErrorMessage"));
            //}

            if (AbpSession.TenantId.HasValue)
            {
                if (!tenantId.HasValue)
                {
                    throw new UserFriendlyException(L("FromTenantToHostImpersonationErrorMessage"));
                }

                if (tenantId.Value != AbpSession.TenantId.Value)
                {
                    throw new UserFriendlyException(L("DifferentTenantImpersonationErrorMessage"));
                }
            }

            return GenerateImpersonationTokenAsync(tenantId, user, false, jwtToken);
        }

        //public Task<string> GetBackToImpersonatorToken()
        //{
        //    if (!AbpSession.ImpersonatorUserId.HasValue)
        //    {
        //        throw new UserFriendlyException(L("NotImpersonatedLoginErrorMessage"));
        //    }

        //    return GenerateImpersonationTokenAsync(AbpSession.ImpersonatorTenantId, AbpSession.ImpersonatorUserId.Value, true);
        //}

        private void CheckCurrentTenant(int? tenantId)
        {
            if (AbpSession.TenantId != tenantId)
            {
                throw new Exception($"Current tenant is different than given tenant. AbpSession.TenantId: {AbpSession.TenantId}, given tenantId: {tenantId}");
            }
        }

        private async Task<string> GenerateImpersonationTokenAsync(int? tenantId, User user, bool isBackToImpersonator, string jwtToken)
        {
            //Create a cache item
            var cacheItem = new ImpersonationCacheItem(
                tenantId,
				user.Id,
                isBackToImpersonator
            );

			cacheItem.JwtToken = jwtToken;

			cacheItem.User = user;

			if (!isBackToImpersonator)
            {
                cacheItem.ImpersonatorTenantId = AbpSession.TenantId;
                try
                {
                    cacheItem.ImpersonatorUserId = AbpSession.GetUserId();
                }
                catch (Exception e)
                {
                    cacheItem.ImpersonatorUserId = user.Id;
                }
            }

            //Create a random token and save to the cache
            var token = Guid.NewGuid().ToString();

            await _cacheManager
                .GetImpersonationCache()
                .SetAsync(token, cacheItem, TimeSpan.FromMinutes(1));

            return token;
        }
    }
}
