using Abp.Application.Services.Dto;
using Common.gAMSPro.Web.Controllers;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Common.gAMSPro.Intfs.Area;
using Common.gAMSPro.Intfs.Area.Dto;

namespace Common.gAMSPro.Web.Controller
{
    [Route("api/[controller]/[action]")]
    public class AreaController : CoreAmsProControllerBase
    {
        private readonly IAreaAppService areaAppService;
        public AreaController(IAreaAppService areaAppService)
        {
            this.areaAppService = areaAppService;
        }
        [HttpPost]
        public async Task<PagedResultDto<CM_AREAS_ENTITY>> AREAS_Search([FromBody] CM_AREAS_ENTITY input)
        {
            return await areaAppService.AREAS_Search(input);
        }
        [HttpPost]
        public async Task<IDictionary<string, object>> AREA_Ins([FromBody] CM_AREAS_ENTITY input)
        {
            return await areaAppService.AREAS_Ins(input);
        }
        [HttpDelete]
        public async Task<IDictionary<string, object>> AREA_Del(string id)
        {
            return await areaAppService.AREAS_Del(id);
        }
        [HttpPost]
        public async Task<IDictionary<string, object>> AREA_Upd([FromBody] CM_AREAS_ENTITY input)
        {
            return await areaAppService.AREAS_Upd(input);
        }
        [HttpPost]
        public async Task<IDictionary<string, object>> AREA_App(string id, string currentUserName)
        {
            return await areaAppService.AREAS_App(id, currentUserName);
        }
        [HttpGet]
        public async Task<CM_AREAS_ENTITY>AREA_ByID(string id)
        {
            return await areaAppService.AREAS_ById(id);
        }
    }
}
