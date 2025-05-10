using Abp.Zero.Ldap.Authentication;
using Abp.Zero.Ldap.Configuration;
using GSOFTcore.gAMSPro.Authorization.Users;
using GSOFTcore.gAMSPro.MultiTenancy;

namespace GSOFTcore.gAMSPro.Authorization.Ldap
{
    public class AppLdapAuthenticationSource : LdapAuthenticationSource<Tenant, User>
    {
        public AppLdapAuthenticationSource(ILdapSettings settings, IAbpZeroLdapModuleConfig ldapModuleConfig)
            : base(settings, ldapModuleConfig)
        {
        }
    }
}