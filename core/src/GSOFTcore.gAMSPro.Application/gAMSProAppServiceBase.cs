using Abp.Application.Services;
using Abp.Authorization;
using Abp.Dependency;
using Abp.IdentityFramework;
using Abp.MultiTenancy;
using Abp.Runtime.Session;
using Abp.Threading;
using Core.gAMSPro.Consts;
using GSOFTcore.gAMSPro.Authorization.Users;
using GSOFTcore.gAMSPro.Helpers;
using GSOFTcore.gAMSPro.MultiTenancy;
using GSOFTcore.gAMSPro.ProcedureHelpers;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro
{
	/// <summary>
	/// Derive your application services from this class.
	/// </summary>
	[AbpAuthorize]
	public abstract class gAMSProAppServiceBase : ApplicationService
    {
        public TenantManager TenantManager { get; set; }

        public UserManager UserManager { get; set; }

        protected IStoreProcedureProvider storeProcedureProvider;

        protected gAMSProAppServiceBase()
        {
            LocalizationSourceName = gAMSProConsts.LocalizationSourceName;
            storeProcedureProvider = IocManager.Instance.Resolve<IStoreProcedureProvider>();
        }

        protected virtual async Task<User> GetCurrentUserAsync()
        {
            var user = await UserManager.FindByIdAsync(AbpSession.GetUserId().ToString());
            if (user == null)
            {
                throw new Exception("There is no current user!");
            }

            return user;
        }

        protected virtual User GetCurrentUser()
        {
            return AsyncHelper.RunSync(GetCurrentUserAsync);
        }

        protected virtual Task<Tenant> GetCurrentTenantAsync()
        {
            using (CurrentUnitOfWork.SetTenantId(null))
            {
                return TenantManager.GetByIdAsync(AbpSession.GetTenantId());
            }
        }

        protected async Task<List<string>> GetBranchsChildIdModel()
        {
            var currentUser = GetCurrentUser();

            var branchId = currentUser.SubbrId;

            var branchs = (await storeProcedureProvider
                .GetDataFromStoredProcedure<CM_BRANCH_GETCHILDIDModel>(CoreStoreProcedureConsts.CM_BRANCH_GETCHILDID, new { BRANCH_ID = branchId }))
                .Select(x => x.BRANCH_ID)
                .ToList();

            return branchs;
        }

        protected virtual Tenant GetCurrentTenant()
        {
            using (CurrentUnitOfWork.SetTenantId(null))
            {
                return TenantManager.GetById(AbpSession.GetTenantId());
            }
        }

        protected virtual void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}