using Abp.Application.Services.Dto;
using Abp.Auditing;
using Castle.Core.Logging;
using Common.gAMSPro.AppMenus;
using Common.gAMSPro.AppMenus.Dto;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Common.gAMSPro.Web.Controllers
{   
    [Route("api/[controller]/[action]")]
    public class AppMenuController : CoreAmsProControllerBase
    {
        private readonly IAppMenuAppService appMenuAppService;
        private readonly ILogger logger;
        public AppMenuController(IAppMenuAppService appMenuAppService, ILogger logger)
        {
            this.appMenuAppService = appMenuAppService;
            this.logger = logger;
        }

        [HttpGet]
        public List<AppMenuDto> GetAllMenus()
        {
            return appMenuAppService.GetAllMenus();
        }

        [HttpPost]
        public async Task<PagedResultDto<TL_MENU_ENTITY>> TL_MENU_Search([FromBody]TL_MENU_ENTITY input)
        {
            return await appMenuAppService.TL_MENU_Search(input);
        }

        [HttpPost]
        public async Task<InsertResult> TL_MENU_Ins([FromBody]TL_MENU_ENTITY input)
        {
            var result = await appMenuAppService.TL_MENU_Ins(input);
            return result;
        }

        [HttpPost]
        public async Task<InsertResult> TL_MENU_Upd([FromBody]TL_MENU_ENTITY input)
        {
            return await appMenuAppService.TL_MENU_Upd(input);
        }

        [HttpGet]
        
        public async Task<TL_MENU_ENTITY> TL_MENU_ById(int id)
        {
            return await appMenuAppService.TL_MENU_ById(id);
        }

        [HttpDelete]
        public async Task<CommonResult> TL_MENU_Del(int id)
        {
            var result = await appMenuAppService.TL_MENU_Del(id);
            return result;
        }

        [HttpPost]
        public async Task<CommonResult> TL_MENU_App(int id, string currentUserName)
        {
            return await appMenuAppService.TL_MENU_App(id, currentUserName);
        }
    }
}
