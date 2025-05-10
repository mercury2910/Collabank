using Abp.Application.Services.Dto;
using Common.gAMSPro.Web.Controllers;
using Core.gAMSPro.Utils;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Common.gAMSPro.Intfs.Khoi;
using Common.gAMSPro.Khois.Dto;
using System.Collections.Generic;

namespace Common.gAMSPro.Web.Controller
{
    [Route("api/[controller]/[action]")]
    public class KhoiController: CoreAmsProControllerBase
    {
        private readonly IKhoiAppService khoiAppService;
        public KhoiController(IKhoiAppService khoiAppService)
        {
            this.khoiAppService = khoiAppService;
        }

        [HttpPost]
        public async Task<PagedResultDto<CM_KHOI_ENTITY>> CM_KHOI_Search([FromBody]CM_KHOI_ENTITY input)
        {
            return await khoiAppService.CM_KHOI_Search(input);
        }

        [HttpPost]
        public async Task<InsertResult> CM_KHOI_Ins([FromBody]CM_KHOI_ENTITY input)
        {
            return await khoiAppService.CM_KHOI_Ins(input);
        }

        [HttpPost]
        public async Task<InsertResult> CM_KHOI_Upd([FromBody]CM_KHOI_ENTITY input)
        {
            return await khoiAppService.CM_KHOI_Upd(input);
        }

        [HttpPost]
        public async Task<CommonResult> CM_KHOI_App(string id, string currentUserName)
        {
            return await khoiAppService.CM_KHOI_App(id, currentUserName);
        }

        [HttpDelete]
        public async Task<CommonResult> CM_KHOI_Del(string id)
        {
            return await khoiAppService.CM_KHOI_Del(id);
        }

        [HttpGet]
        public async Task<CM_KHOI_ENTITY> CM_KHOI_ById(string id)
        {
            return await khoiAppService.CM_KHOI_ById(id);
        }
        [HttpGet]
        public async Task<List<CM_KHOI_ENTITY>> CM_KHOI_Lst()
        {
            return await khoiAppService.CM_KHOI_Lst();
        }

        [HttpGet]
        public async Task<List<CM_KHOI_DT_ENTITY>> CM_KHOI_DT_Lst()
        {
            return await khoiAppService.CM_KHOI_DT_Lst();
        }

        [HttpPost]
        public async Task<PagedResultDto<CM_KHOI_DT_ENTITY>> CM_KHOI_DT_Search([FromBody] CM_KHOI_DT_ENTITY input)
        {
            return await khoiAppService.CM_KHOI_DT_Search(input);
        }
    }
}
