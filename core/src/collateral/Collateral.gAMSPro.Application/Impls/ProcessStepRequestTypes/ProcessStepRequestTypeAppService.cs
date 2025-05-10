using Abp.Authorization;
using System.Threading.Tasks;
using Collateral.gAMSPro.ProcessStepRequestTypes.Dto;
using Collateral.gAMSPro.Utils;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Core.Authorization;
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.ProcessStepActions.Dto;

namespace Collateral.gAMSPro.ProcessStepRequestTypes
{
    [AbpAuthorize]
    public class ProcessStepRequestTypeAppService : gAMSProCollateralAppServiceBase, IProcessStepRequestTypeAppService
    {
        private readonly IProcessStepRequestTypeService _processStepRequestTypeService;

        public ProcessStepRequestTypeAppService(IProcessStepRequestTypeService processStepRequestTypeService)
        {
            _processStepRequestTypeService = processStepRequestTypeService;
        }

        #region Public Method

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.RequestType, gAMSProCorePermissions.Action.View)]
        public Task<ProcessStepRequestTypeEntity> GetProcessStepRequestTypeById(int id)
        {
            return _processStepRequestTypeService.GetProcessStepRequestTypeById(id);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.RequestType, gAMSProCorePermissions.Action.Search)]
        public Task<PagedResultDto<GetProcessStepRequestTypeDto>> GetProcessStepRequestTypeListFilter(ProcessStepRequestTypeFilterDto processStepRequestTypeFilter)
        {
            return _processStepRequestTypeService.GetProcessStepRequestTypeListFilter(processStepRequestTypeFilter);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.RequestType, gAMSProCorePermissions.Action.Create)]
        public Task<ResultDto> CreateProcessStepRequestTypes(List<CreateProcessStepRequestTypeDto> inputs)
        {
            return _processStepRequestTypeService.CreateProcessStepRequestTypes(inputs);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.RequestType, gAMSProCorePermissions.Action.Update)]
        public Task<ResultDto> UpdateProcessStepRequestTypes(List<UpdateProcessStepRequestTypeDto> inputs)
        {
            return _processStepRequestTypeService.UpdateProcessStepRequestTypes(inputs);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.RequestType, gAMSProCorePermissions.Action.Delete)]
        public Task<ResultDto> DeleteProcessStepRequestTypesByIds(List<int> ids)
        {
            return _processStepRequestTypeService.DeleteProcessStepRequestTypesByIds(ids);
        }

        #endregion
    }


}
