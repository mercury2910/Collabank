using Abp.Authorization;
using Common.gAMSPro.Consts;
using Common.gAMSPro.Intfs.WorkflowRejectDetails;
using Common.gAMSPro.Intfs.WorkflowRejectDetails.Dto;
using Core.gAMSPro;
using GSOFTcore.gAMSPro.Authorization;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Common.gAMSPro.Impls.WorkflowRejectDetails
{
	[AbpAuthorize]
    public class WorkflowRejectDetailAppService : gAMSProCoreAppServiceBase, IWorkflowRejectDetailAppService
    {
        [AbpAuthorize(AppPermissions.Pages_Administration_CM_WORKFLOW_REJECT_DETAIL)]

        public async Task<List<CM_WORKFLOW_REJECT_DETAIL_ENTITY>> CM_WORKFLOW_REJECT_DETAIL_List(string transactionId)
        {
            return await storeProcedureProvider.GetDataFromStoredProcedure<CM_WORKFLOW_REJECT_DETAIL_ENTITY>(
                CommonStoreProcedureConsts.CM_WORKFLOW_REJECT_DETAIL_LIST, new
                {
                    TRANSACTION_ID = transactionId
                });
        }
    }
}
