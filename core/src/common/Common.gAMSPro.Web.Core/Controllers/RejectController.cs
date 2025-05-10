using Abp.Application.Services.Dto;
using Common.gAMSPro.Reject;
using Common.gAMSPro.Reject.Dto;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Common.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]
    public class RejectController : CoreAmsProControllerBase
    {
        readonly IRejectAppService rejectAppService;

        public RejectController(IRejectAppService rejectAppService)
        {
            this.rejectAppService = rejectAppService;
        }


        [HttpPost]
        public async Task<PagedResultDto<CM_REJECT_LOG_ENTITY>> CM_REJECT_Search([FromBody]CM_REJECT_LOG_ENTITY input)
        {
            return await rejectAppService.CM_REJECT_LOG_Search(input);
        }

        [HttpPost]
        public async Task<InsertResult> CM_REJECT_Ins([FromBody]CM_REJECT_LOG_ENTITY input)
        {
            return await rejectAppService.CM_REJECT_LOG_Ins(input);
        }

    

        [HttpGet]
        public async Task<CM_REJECT_LOG_ENTITY> CM_REJECT_ById(string trd_id,string stage)
        {
            return await rejectAppService.CM_REJECT_LOG_ById(trd_id,stage);
        }

      
    }
}
