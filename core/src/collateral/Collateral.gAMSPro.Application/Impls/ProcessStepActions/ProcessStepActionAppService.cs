using Abp.Authorization;
using System.Threading.Tasks;
using Collateral.gAMSPro.ProcessStepActions.Dto;
using Collateral.gAMSPro.Utils;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Core.Authorization;
using System.Collections.Generic;
using Abp.Application.Services.Dto;

namespace Collateral.gAMSPro.ProcessStepActions
{
    [AbpAuthorize]
    public class ProcessStepActionAppService : gAMSProCollateralAppServiceBase, IProcessStepActionAppService
    {
        private readonly IProcessStepActionService _processStepActionService;

        public ProcessStepActionAppService(IProcessStepActionService processStepActionService)
        {
            _processStepActionService = processStepActionService;
        }

        #region Public Method

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.ProcessStep, gAMSProCorePermissions.Action.Search)]
        public Task<PagedResultDto<GetProcessStepActionDto>> GetProcessStepActionListFilter(ProcessStepActionFilterDto processStepActionFilter)
        {
            return _processStepActionService.GetProcessStepActionListFilter(processStepActionFilter);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.ProcessStep, gAMSProCorePermissions.Action.Create)]
        public Task<ResultDto> CreateProcessStepActions(List<CreateProcessStepActionDto> inputs)
        {
            return _processStepActionService.CreateProcessStepActions(inputs);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.ProcessStep, gAMSProCorePermissions.Action.Update)]
        public Task<ResultDto> UpdateProcessStepActions(List<UpdateProcessStepActionDto> inputs)
        {
            return _processStepActionService.UpdateProcessStepActions(inputs);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.ProcessStep, gAMSProCorePermissions.Action.Delete)]
        public Task<ResultDto> DeleteProcessStepActionsByIds(List<int> ids)
        {
            return _processStepActionService.DeleteProcessStepActionsByIds(ids);
        }

        #endregion
    }


}
