using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Dependency;
using Abp.Runtime.Caching;
using Common.gAMSPro;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Configuration;
using Common.gAMSPro.Core.Authorization;
using GSOFTcore.gAMSPro.Authorization;
using GSOFTcore.gAMSPro.Authorization.Permissions;
using GSOFTcore.gAMSPro.Caching.Dto;
using GSOFTcore.gAMSPro.Core.Authorization.Permissions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Caching
{
    public class CachingAppService : gAMSProAppServiceBase, ICachingAppService
    {
        private readonly ICacheManager _cacheManager;
        private IPermissionAppHelper permissionAppHelper;

        private readonly string _systemRootPath;
        private readonly string _tempPath;
       
        public CachingAppService(ICacheManager cacheManager, IPermissionAppHelper permissionAppHelper, IHostingEnvironment env)
        {
            _cacheManager = cacheManager;
            this.permissionAppHelper = permissionAppHelper;
            var appConfiguration = env.GetAppConfiguration();
            _systemRootPath = env.ContentRootPath;
            _tempPath = _systemRootPath + "/wwwroot" + appConfiguration["App:FileUploadTempPath"];
        }

        public ListResultDto<CacheDto> GetAllCaches()
        {
            var caches = _cacheManager.GetAllCaches()
                                        .Select(cache => new CacheDto
                                        {
                                            Name = cache.Name
                                        })
                                        .ToList();


            return new ListResultDto<CacheDto>(caches);
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Maintenance, gAMSProCorePermissions.Action.Update)]

        public async Task ClearCache(EntityDto<string> input)
        {
            var cache = _cacheManager.GetCache(input.Id);
            await cache.ClearAsync();
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Maintenance, gAMSProCorePermissions.Action.Update)]

        public async Task ClearAllCaches()
        {
            var caches = _cacheManager.GetAllCaches();
            foreach (var cache in caches)
            {
                await cache.ClearAsync();
            }
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Maintenance, gAMSProCorePermissions.Action.Update)]

        public void ClearPermissionAndRole()
        {
            try
            {
                var permission = IocManager.Instance.IocContainer.Resolve<gAMSProCommonAuthorizationProvider>();
                var permissionBase = IocManager.Instance.IocContainer.Resolve<AppAuthorizationProvider>();

                var allPermissions = PermissionManager.GetAllPermissions();

                if (allPermissions != null)
                {
                    foreach (var p in allPermissions)
                    {
                        permissionAppHelper.RemovePermission(p.Name);
                    }
                }

                var permissionDict = ((Dictionary<string, Permission>)PermissionManager.GetType().GetField("Permissions", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).GetValue(PermissionManager));
                var method = permissionDict.GetType().GetMethod("AddAllPermissions");

                permissionBase.SetPermissions((IPermissionDefinitionContext)PermissionManager);
                permission.SetPermissions((IPermissionDefinitionContext)PermissionManager);
                method.Invoke(permissionDict, null);


            }
            catch (Exception e)
            {
                throw e;
            }
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Maintenance, gAMSProCorePermissions.Action.Update)]

        public void ClearTmpFolderUpload()
        {
            var path =  _tempPath;
            if(Directory.Exists(path))
            {
                Directory.Delete(path, true);
            }
        }
    }
}