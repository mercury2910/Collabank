using Abp.Application.Services;
using GSOFTcore.gAMSPro.Authorization.Permissions.Dto;
using System.Collections.Generic;

namespace Common.gAMSPro.Permissions
{
    public interface IAppPermissionAppService : IApplicationService
    {
        List<FlatPermissionDto> GetAllAppPermissions();
        List<FlatPermissionDto> GetAllAppPermissionsForEdit();
    }
}
