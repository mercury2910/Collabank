using Common.gAMSPro.Intfs.WorkflowRejectDetails;
using Common.gAMSPro.Intfs.WorkflowRejectDetails.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Common.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]
    public class WorkflowRejectDetailController : CoreAmsProControllerBase
    {
        private readonly IWorkflowRejectDetailAppService workflowRejectDetailAppService;

        public WorkflowRejectDetailController(IWorkflowRejectDetailAppService workflowRejectDetailAppService)
        {
            this.workflowRejectDetailAppService = workflowRejectDetailAppService;
        }

       
        
    }
}
