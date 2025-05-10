using Abp.Authorization;
using GSOFTcore.gAMSPro.Authorization.Roles;
using GSOFTcore.gAMSPro.Authorization.Users;

namespace GSOFTcore.gAMSPro.Authorization
{
    public class PermissionChecker : PermissionChecker<Role, User>
    {
        public PermissionChecker(UserManager userManager)
            : base(userManager)
        {

        }
    }
}
