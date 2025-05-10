using Common.gAMSPro.Permissions;
using GSOFTcore.gAMSPro.Authorization.Permissions.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Common.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]
    public class AppPermissionController : CoreAmsProControllerBase
    {
        readonly IAppPermissionAppService appPermissionAppService;

        public AppPermissionController(IAppPermissionAppService appPermissionAppService)
        {
            this.appPermissionAppService = appPermissionAppService;
        }

        [HttpGet]
        public List<FlatPermissionDto> GetAllAppPermissions()
        {
            return appPermissionAppService.GetAllAppPermissions();
        }

    }
}
