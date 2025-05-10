using Abp.Authorization;
using Abp.Localization;
using Core.gAMSPro;
using GSOFTcore.gAMSPro.Authorization;
using GSOFTcore.gAMSPro.Authorization.Permissions.Dto;
using System.Collections.Generic;
using System.Linq;

namespace Common.gAMSPro.Permissions
{
	[AbpAuthorize]
    public class AppPermissionAppService : gAMSProCoreAppServiceBase, IAppPermissionAppService
    {
        [AbpAuthorize(AppPermissions.Pages_Administration_Roles_Create, AppPermissions.Pages_Administration_Roles_Edit)]

        public List<FlatPermissionDto> GetAllAppPermissions()
        {
            var permissions = PermissionManager.GetAllPermissions();
            return ObjectMapper.Map<List<FlatPermissionDto>>(permissions).OrderBy(p => p.DisplayName).ToList();
        }
        [AbpAuthorize(AppPermissions.Pages_Administration_Roles_Create, AppPermissions.Pages_Administration_Roles_Edit)]

        public List<FlatPermissionDto> GetAllAppPermissionsForEdit()
        {
            var permissions = PermissionManager.GetAllPermissions()
                                .Where(x => ((LocalizableString)x.Description).Name != "HasToolbar").ToList();
            return ObjectMapper.Map<List<FlatPermissionDto>>(permissions).OrderBy(p => p.DisplayName).ToList();
        }

    }
}
