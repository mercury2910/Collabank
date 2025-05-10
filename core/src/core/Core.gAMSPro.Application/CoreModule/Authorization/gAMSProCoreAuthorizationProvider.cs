using Abp.Authorization;
using Abp.Configuration.Startup;
using Abp.Localization;
using Common.gAMSPro.Core.Authorization;
using System.Linq;

namespace Core.gAMSPro.Core.Authorization
{
    /// <summary>
    /// Application's authorization provider.
    /// Defines permissions for the application.
    /// See <see cref="AppPermissions"/> for all permission names.
    /// </summary>
    public class gAMSProCoreAuthorizationProvider : AuthorizationProvider
    {
        private readonly bool _isMultiTenancyEnabled;

        public gAMSProCoreAuthorizationProvider(bool isMultiTenancyEnabled)
        {
            _isMultiTenancyEnabled = isMultiTenancyEnabled;
        }

        public gAMSProCoreAuthorizationProvider(IMultiTenancyConfig multiTenancyConfig)
        {
            _isMultiTenancyEnabled = multiTenancyConfig.IsEnabled;
        }

        public override void SetPermissions(IPermissionDefinitionContext context)
        {
            //COMMON PERMISSIONS (FOR BOTH OF TENANTS AND HOST)
            Permission pages = context.GetPermissionOrNull(gAMSProCorePermissions.Pages) ?? context.CreatePermission(gAMSProCorePermissions.Pages, L("Pages"));

            //var administration = GetPermission(pages, gAMSProCorePermissions.Prefix.Administration) ?? pages.CreateChildPermission(gAMSProCorePermissions.Prefix.Administration, L("Administration"));

            //var branchs = administration.CreateChildPermission(gAMSProCorePermissions.Pages_Administration_Branchs, L("Branchs"));
            //branchs.CreateChildPermission(gAMSProCorePermissions.Pages_Administration_Branchs_Create, L("CreatingNewBranch"), L(AppPermissionGroupConsts.Add));
            //branchs.CreateChildPermission(gAMSProCorePermissions.Pages_Administration_Branchs_Edit, L("EditingBranch"), L(AppPermissionGroupConsts.Update));
            //branchs.CreateChildPermission(gAMSProCorePermissions.Pages_Administration_Branchs_Delete, L("DeletingBranch"), L(AppPermissionGroupConsts.Delete));
            //branchs.CreateChildPermission(gAMSProCorePermissions.Pages_Administration_Branchs_Approve, L("ApprovingBranch"), L(AppPermissionGroupConsts.Approve));
        }

        //public static void CreatePagePermissions(Permission parentPermission,string pageName)
        //{
        //    var actions = typeof(gAMSProCorePermissions.Action).GetType()
        //      .GetFields(BindingFlags.Public | BindingFlags.Static)
        //      .Select(f => f.GetValue(null)).ToList();

        //    foreach(var action in actions)
        //    {
        //        var premissionName = parentPermission.Name + "." + pageName + "." + action;
        //        parentPermission.CreateChildPermission(premissionName, L(pageName + action));
        //    }
        //}

        private static ILocalizableString L(string name)
        {
            return new LocalizableString(name, gAMSProConsts.LocalizationSourceName);
        }

        private Permission GetPermission(Permission parent, string childName)
        {
            return parent.Children.Where(x => x.Name.Equals(childName)).FirstOrDefault();
        }
    }
}
