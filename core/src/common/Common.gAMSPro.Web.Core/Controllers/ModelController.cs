using Abp.Application.Services.Dto;
using Common.gAMSPro.Models;
using Common.gAMSPro.Models.Dto;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Common.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]
    public class ModelController : CoreAmsProControllerBase
    {
        readonly IModelAppService modelAppService;

        public ModelController(IModelAppService modelAppService)
        {
            this.modelAppService = modelAppService;
        }

        [HttpPost]
        public async Task<PagedResultDto<CM_MODEL_ENTITY>> CM_MODEL_Search([FromBody]CM_MODEL_ENTITY input)
        {
            return await modelAppService.CM_MODEL_Search(input);
        }

        [HttpPost]
        public async Task<InsertResult> CM_MODEL_Ins([FromBody]CM_MODEL_ENTITY input)
        {
            return await modelAppService.CM_MODEL_Ins(input);
        }

        [HttpPost]
        public async Task<InsertResult> CM_MODEL_Upd([FromBody]CM_MODEL_ENTITY input)
        {
            return await modelAppService.CM_MODEL_Upd(input);
        }

        [HttpGet]
        public async Task<CM_MODEL_ENTITY> CM_MODEL_ById(string id)
        {
            return await modelAppService.CM_MODEL_ById(id);
        }

        [HttpDelete]
        public async Task<CommonResult> CM_MODEL_Del(string id)
        {
            return await modelAppService.CM_MODEL_Del(id);
        }

        [HttpPost]
        public async Task<CommonResult> CM_MODEL_App(string id, string currentUserName)
        {
            return await modelAppService.CM_MODEL_App(id, currentUserName);
        }
    }
}
