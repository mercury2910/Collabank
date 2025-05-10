//using Abp.Application.Features;
//using Abp.Authorization;
//using Abp.Localization;
//using Abp.MultiTenancy;
//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace GSOFTcore.gAMSPro.Authorization.Permissions
//{
//    public static class AppPermissionHelper
//    {
//        public static AppPermission CreateChildAppPermission(this AppPermission appPermission, 
//            string name, 
//            ILocalizableString displayName = null,
//            string group = "",
//            ILocalizableString description = null, 
//            MultiTenancySides multiTenancySides = MultiTenancySides.Tenant | MultiTenancySides.Host, 
//            IFeatureDependency featureDependency = null)
//        {
//            var permisison = appPermission.CreateChildPermission(name, displayName, description, multiTenancySides, featureDependency);
//            return new AppPermission(permisison.Name, permisison.DisplayName, permisison.Description, permisison.MultiTenancySides, permisison.FeatureDependency, group);
//        }
//    }
//}
