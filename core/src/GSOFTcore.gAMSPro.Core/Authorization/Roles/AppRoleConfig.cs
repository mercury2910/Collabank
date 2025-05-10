using Abp.MultiTenancy;
using Abp.Zero.Configuration;

namespace GSOFTcore.gAMSPro.Authorization.Roles
{
    public static class AppRoleConfig
    {
        public static void Configure(IRoleManagementConfig roleManagementConfig)
        {
			////Static host roles

			//roleManagementConfig.StaticRoles.Add(
			//	new StaticRoleDefinition(
			//		"DV_QUYEN_03",
			//		MultiTenancySides.Host,
			//		grantAllPermissionsByDefault: true)
			//	);

			////Static tenant roles

			//roleManagementConfig.StaticRoles.Add(
			//	new StaticRoleDefinition(
			//		"DV_QUYEN_03",
			//		MultiTenancySides.Tenant,
			//		grantAllPermissionsByDefault: true)
			//	);

			//roleManagementConfig.StaticRoles.Add(
			//	 new StaticRoleDefinition(
			//		 "DV_QUYEN_03",
			//		 MultiTenancySides.Tenant,
			//		 grantAllPermissionsByDefault: true)
			//	 );

			//roleManagementConfig.StaticRoles.Add(
			//	new StaticRoleDefinition(
			//		StaticRoleNames.Tenants.User,
			//		MultiTenancySides.Tenant)
			//	);
		}
    }
}
