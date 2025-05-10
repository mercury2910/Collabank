using Abp.Authorization.Users;
using GSOFTcore.gAMSPro.Authorization.Users;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Authorization
{
    public static class UserManagerExtensions
    {
        public static async Task<User> GetAdminAsync(this UserManager userManager)
        {
            return await userManager.FindByNameAsync(AbpUserBase.AdminUserName);
        }
    }
}
