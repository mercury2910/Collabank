using Abp.Application.Services.Dto;
using Abp.Authorization;
using Collateral.gAMSPro.ProcessSteps.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Core.Authorization;
using Collateral.gAMSPro.Utils;

namespace Collateral.gAMSPro.ProcessSteps
{
    [AbpAuthorize]
    public class ProcessStepAppService : gAMSProCollateralAppServiceBase, IProcessStepAppService
    {
        private readonly IProcessStepService _processStepService;

        public ProcessStepAppService(IProcessStepService processStepService)
        {
            _processStepService = processStepService;
        }

        #region Public Method

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.ProcessStep, gAMSProCorePermissions.Action.View)]
        public Task<ProcessStepDto> GetProcessStepById(int id)
        {
            return _processStepService.GetProcessStepById(id);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.ProcessStep, gAMSProCorePermissions.Action.View)]
        public Task<List<string>> GetProcessStepNameList()
        {
            return _processStepService.GetProcessStepNameList();
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.ProcessStep, gAMSProCorePermissions.Action.Search)]
        public Task<PagedResultDto<ProcessStepDto>> GetProcessStepListFilter(ProcessStepFilterDto ProcessStepFilter)
        {
            return _processStepService.GetProcessStepListFilter(ProcessStepFilter);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.ProcessStep, gAMSProCorePermissions.Action.Create)]
        public Task<ResultDto> CreateProcessStep(CreateProcessStepDto input)
        {
            return _processStepService.CreateProcessStep(input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.ProcessStep, gAMSProCorePermissions.Action.Update)]
        public Task<ResultDto> UpdateProcessStep(UpdateProcessStepDto input)
        {
            return _processStepService.UpdateProcessStep(input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.ProcessStep, gAMSProCorePermissions.Action.Delete)]
        public Task<ResultDto> DeleteProcessStepById(int id)
        {
            return _processStepService.DeleteProcessStepById(id);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.ProcessStep, gAMSProCorePermissions.Action.Approve)]
        public Task<ResultDto> ApproveProcessStep(int id)
        {
            return _processStepService.ApproveProcessStep(id);
        }

        #endregion
    }
}
