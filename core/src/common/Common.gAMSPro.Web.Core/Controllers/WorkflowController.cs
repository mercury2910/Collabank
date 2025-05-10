using Abp.Application.Services.Dto;
using Common.gAMSPro.Intfs.Workflows.Dto;
using Common.gAMSPro.Workflows;
using Common.gAMSPro.Workflows.Dto;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Common.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]
    public class WorkflowController : CoreAmsProControllerBase
    {
        private readonly IWorkflowAppService workflowAppService;

        public WorkflowController(IWorkflowAppService workflowAppService)
        {
            this.workflowAppService = workflowAppService;
        }

        [HttpPost]
        public async Task<PagedResultDto<CM_WORKFLOW_ENTITY>> CM_WORKFLOW_Search([FromBody]CM_WORKFLOW_ENTITY input)
        {
            return await workflowAppService.CM_WORKFLOW_Search(input);
        }

        [HttpPost]
        public async Task<FileDto> CM_WORKFLOW_ToExcel([FromBody]CM_WORKFLOW_ENTITY input)
        {
            return await workflowAppService.CM_WORKFLOW_ToExcel(input);
        }

        [HttpPost]
        public async Task<InsertResult> CM_WORKFLOW_Ins([FromBody]CM_WORKFLOW_ENTITY input)
        {
            return await workflowAppService.CM_WORKFLOW_Ins(input);
        }

        [HttpPost]
        public async Task<InsertResult> CM_WORKFLOW_Upd([FromBody]CM_WORKFLOW_ENTITY input)
        {
            return await workflowAppService.CM_WORKFLOW_Upd(input);
        }

        [HttpGet]
        public async Task<CM_WORKFLOW_ENTITY> CM_WORKFLOW_ById(string id)
        {
            return await workflowAppService.CM_WORKFLOW_ById(id);
        }

        [HttpDelete]
        public async Task<CommonResult> CM_WORKFLOW_Del(string id)
        {
            return await workflowAppService.CM_WORKFLOW_Del(id);
        }

        [HttpPost]
        public async Task<CommonResult> CM_WORKFLOW_App(string id, string currentUserName)
        {
            return await workflowAppService.CM_WORKFLOW_App(id, currentUserName);
        }

        [HttpPost]
        public async Task<CommonResult> CM_WORKFLOW_TRANSACTION_Reject([FromBody]CM_WORKFLOW_REJECT_MODEL input)
        {
            return await workflowAppService.CM_WORKFLOW_TRANSACTION_Reject(input);
        }
    }
}
