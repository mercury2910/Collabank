using Abp.Application.Services;
using Common.gAMSPro.Intfs.WorkflowRejectDetails.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Common.gAMSPro.Intfs.WorkflowRejectDetails
{
    public interface IWorkflowRejectDetailAppService : IApplicationService
    {
        Task<List<CM_WORKFLOW_REJECT_DETAIL_ENTITY>> CM_WORKFLOW_REJECT_DETAIL_List(string transactionId);
    }
}
