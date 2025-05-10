using GSOFTcore.gAMSPro.Authorization.Permissions.Dto;
using System.Collections.Generic;

namespace GSOFTcore.gAMSPro.Authorization.Users.Dto
{
    public class GetUserPermissionsForEditOutput
    {
        public List<FlatPermissionDto> Permissions { get; set; }

        public List<string> GrantedPermissionNames { get; set; }
    }
}