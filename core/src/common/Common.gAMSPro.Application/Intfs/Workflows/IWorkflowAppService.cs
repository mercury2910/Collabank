using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Common.gAMSPro.Intfs.Workflows.Dto;
using Common.gAMSPro.Workflows.Dto;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Dto;
using System.Threading.Tasks;

namespace Common.gAMSPro.Workflows
{
    public interface IWorkflowAppService : IApplicationService
    {
        Task<PagedResultDto<CM_WORKFLOW_ENTITY>> CM_WORKFLOW_Search(CM_WORKFLOW_ENTITY input);
        Task<FileDto> CM_WORKFLOW_ToExcel(CM_WORKFLOW_ENTITY input);
        Task<InsertResult> CM_WORKFLOW_Ins(CM_WORKFLOW_ENTITY input);
        Task<InsertResult> CM_WORKFLOW_Upd(CM_WORKFLOW_ENTITY input);
        Task<CommonResult> CM_WORKFLOW_Del(string id);
        Task<CommonResult> CM_WORKFLOW_App(string id, string currentUserName);
        Task<CM_WORKFLOW_ENTITY> CM_WORKFLOW_ById(string id);
        Task<CommonResult> CM_WORKFLOW_TRANSACTION_Reject(CM_WORKFLOW_REJECT_MODEL input);
    }
}

