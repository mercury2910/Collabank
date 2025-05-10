using Abp.Authorization.Users;
using Abp.Domain.Repositories;
using Abp.Runtime.Session;
using Common.gAMSPro.Models;
using GSOFTcore.gAMSPro.Authorization.Roles;
using GSOFTcore.gAMSPro.Authorization.Users;
using GSOFTcore.gAMSPro.Authorization.Users.Dto;
using GSOFTcore.gAMSPro.Authorization.Users.Profile.Dto;
using GSOFTcore.gAMSPro.Editions;
using GSOFTcore.gAMSPro.Helper;
using GSOFTcore.gAMSPro.Sessions.Dto;
using GSOFTcore.gAMSPro.Storage;
using GSOFTcore.gAMSPro.UiCustomization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Sessions
{
	[Abp.Authorization.AbpAllowAnonymous]
	public class SessionAppService : gAMSProAppServiceBase, ISessionAppService
	{
		private readonly IUiThemeCustomizerFactory _uiThemeCustomizerFactory;
		private readonly IRepository<CM_BRANCH, string> branchRepository;
		private readonly IRepository<CM_DEPARTMENT, string> depRepository;
		private readonly IMemoryCache memoryCache;
		private readonly IRepository<User, long> userRepository;
		private readonly IBinaryObjectManager binaryObjectManager;
		private readonly IDetailLoggerHelper detailLoggerHelper;
		private readonly RoleManager roleManager; 
		private readonly IRepository<SYS_PARAMETERS, decimal> NameRoleRepository;
		private readonly IRepository<UserRole, long> userRoleRepository;

		public SessionAppService(IUiThemeCustomizerFactory uiThemeCustomizerFactory
			, IRepository<CM_BRANCH, string> branchRepository
			, IRepository<User, long> userRepository
			, IBinaryObjectManager binaryObjectManager
			, IDetailLoggerHelper detailLoggerHelper
			, IRepository<CM_DEPARTMENT, string> depRepository
			, IMemoryCache memoryCache
			, IRepository<SYS_PARAMETERS, decimal> NameRoleRepository
			, RoleManager roleManager
			, IRepository<UserRole, long> userRoleRepository
			)
		{
			_uiThemeCustomizerFactory = uiThemeCustomizerFactory;
			this.branchRepository = branchRepository;
			this.memoryCache = memoryCache;
			this.userRepository = userRepository;
			this.binaryObjectManager = binaryObjectManager;
			this.detailLoggerHelper = detailLoggerHelper;
			this.depRepository = depRepository;
			this.NameRoleRepository = NameRoleRepository;
			this.roleManager = roleManager;
			this.userRoleRepository = userRoleRepository;
		}

		public async Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformations()
		{
			var key = detailLoggerHelper.StartLog("api/Session/GetCurrentLoginInformations");
			var output = new GetCurrentLoginInformationsOutput
			{
				Application = new ApplicationInfoDto
				{
					Version = AppVersionHelper.Version,
					ReleaseDate = AppVersionHelper.ReleaseDate,
					Features = new Dictionary<string, bool>(),
					Currency = gAMSProConsts.Currency,
					CurrencySign = gAMSProConsts.CurrencySign,
					AllowTenantsToChangeEmailSettings = gAMSProConsts.AllowTenantsToChangeEmailSettings
				}
			};


			var uiCustomizer = await _uiThemeCustomizerFactory.GetCurrentUiCustomizer();
			output.Theme = await uiCustomizer.GetUiSettings();

			detailLoggerHelper.ActionLog(key, "ThemeAndettings");

			//        if (AbpSession.TenantId.HasValue)
			//        {

			//output.Tenant = ObjectMapper
			//                .Map<TenantLoginInfoDto>(await TenantManager
			//                    .Tenants
			//                    .Include(t => t.Edition)
			//                    .FirstAsync(t => t.Id == AbpSession.GetTenantId()));
			//        }
			
			if (AbpSession.UserId.HasValue)
			{
				var userQuery = userRepository.GetAll().IgnoreQueryFilters();
				var branchQuery = branchRepository.GetAll().IgnoreQueryFilters();
				var depQuery = depRepository.GetAll().IgnoreQueryFilters();
				var nameRoleQuery = NameRoleRepository.GetAll().IgnoreQueryFilters();
				var roleQuery = roleManager.Roles;
				var userRole = userRoleRepository.GetAll().IgnoreQueryFilters();
				var roleKeys = (from user in userQuery
								join userRoles in userRole on user.Id equals userRoles.UserId
								join roles in roleQuery on userRoles.RoleId equals roles.Id
								join nameroles in nameRoleQuery on roles.DisplayName equals nameroles.ParaValue
								where user.Id == AbpSession.UserId
								select new
								{
									nameroles.ParaKey
								}
					).Distinct().ToList();

				output.RoleKeys = roleKeys.Select(x => x.ParaKey.ToString()).ToList();
					
				var result = (from user in userQuery
							  join b in branchQuery on user.SubbrId equals b.Id
							  join d in depQuery on user.DEP_ID equals d.Id into departments
							  from d in departments.DefaultIfEmpty()
							  where user.Id == AbpSession.UserId
							  select new
							  {
								  user,
								  b,
								  d.DEP_NAME
							  }).FirstOrDefault();

				CM_BRANCH branch = new CM_BRANCH();

				if (result != null)
				{
					output.User = ObjectMapper.Map<UserLoginInfoDto>(result.user);
					branch = result.b;

					if (branch == null)
					{
						branch = new CM_BRANCH();
					}
				}

				output.User.BranchName = branch.BRANCH_NAME;
				output.User.BranchCode = branch.BRANCH_CODE;
				output.User.TaxNo = branch.TAX_NO;
				output.User.Branch = branch;
				output.User.DEP_NAME = result.DEP_NAME;

				if(output.User.Branch.BRANCH_TYPE != "HS")
				{
					output.User.DEP_ID = null;
					output.User.DEP_NAME = null;
				}

				if (result.user.ProfilePictureId != null)
				{
					output.User.ProfilePicture = await GetProfilePictureByIdInternal(result.user.ProfilePictureId.Value);
				}

				//memoryCache.Set<List<string>>($"Branchs_{AbpSession.UserId}", await GetBranchsChildIdModel());
			}

			detailLoggerHelper.ActionLog(key, "UserAndBranch");


			if (output.Tenant == null)
			{
				detailLoggerHelper.EndLog(key);
				return output;
			}

			if (output.Tenant.Edition != null)
			{
				output.Tenant.Edition.IsHighestEdition = IsEditionHighest(output.Tenant.Edition.Id);
			}

			output.Tenant.SubscriptionDateString = GetTenantSubscriptionDateString(output);
			output.Tenant.CreationTimeString = output.Tenant.CreationTime.ToString("d");
			detailLoggerHelper.ActionLog(key, "Tennant");

			detailLoggerHelper.EndLog(key);

			return output;

		}

		private async Task<byte[]> GetProfilePictureByIdOrNull(Guid profilePictureId)
		{
			var file = await binaryObjectManager.GetOrNullAsync(profilePictureId);
			if (file == null)
			{
				return null;
			}

			return file.Bytes;
		}

		private async Task<GetProfilePictureOutput> GetProfilePictureByIdInternal(Guid profilePictureId)
		{
			var bytes = await GetProfilePictureByIdOrNull(profilePictureId);
			if (bytes == null)
			{
				return new GetProfilePictureOutput(string.Empty);
			}

			return new GetProfilePictureOutput(Convert.ToBase64String(bytes));
		}

		private bool IsEditionHighest(int editionId)
		{
			var topEdition = GetHighestEditionOrNullByMonthlyPrice();
			if (topEdition == null)
			{
				return false;
			}

			return editionId == topEdition.Id;
		}

		private SubscribableEdition GetHighestEditionOrNullByMonthlyPrice()
		{
			var editions = TenantManager.EditionManager.Editions;
			if (editions == null || !editions.Any())
			{
				return null;
			}

			return editions.Cast<SubscribableEdition>()
				.OrderByDescending(e => e.MonthlyPrice)
				.FirstOrDefault();
		}

		private string GetTenantSubscriptionDateString(GetCurrentLoginInformationsOutput output)
		{
			return output.Tenant.SubscriptionEndDateUtc == null
				? L("Unlimited")
				: output.Tenant.SubscriptionEndDateUtc?.ToString("d");
		}

		public async Task<UpdateUserSignInTokenOutput> UpdateUserSignInToken()
		{
			if (AbpSession.UserId <= 0)
			{
				throw new Exception(L("ThereIsNoLoggedInUser"));
			}

			var user = await UserManager.GetUserAsync(AbpSession.ToUserIdentifier());
			user.SetSignInToken();
			return new UpdateUserSignInTokenOutput
			{
				SignInToken = user.SignInToken,
				EncodedUserId = Convert.ToBase64String(Encoding.UTF8.GetBytes(user.Id.ToString())),
				EncodedTenantId = user.TenantId.HasValue
					? Convert.ToBase64String(Encoding.UTF8.GetBytes(user.TenantId.Value.ToString()))
					: ""
			};
		}
	}
}