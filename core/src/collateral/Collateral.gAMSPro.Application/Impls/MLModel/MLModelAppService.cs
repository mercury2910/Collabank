using Abp.Authorization;
using System.Collections.Generic;
using System.Threading.Tasks;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Core.Authorization;
using Collateral.gAMSPro.MLModels;
using Collateral.gAMSPro.MLModel.Dto;
using Collateral.gAMSPro.Locations.Dto;
using Collateral.gAMSPro.Employee.Dto;
using Abp.Application.Services.Dto;

namespace Collateral.gAMSPro.Locations
{
    [AbpAuthorize]
    public class MLModelAppService : gAMSProCollateralAppServiceBase, IMLModelAppService
    {
        private IMLModelService _modelService;

        public MLModelAppService(IMLModelService modelService)
        {
            _modelService = modelService;
        }

        #region Public Method
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Request, gAMSProCorePermissions.Action.Search)]
        public Task<List<PredictRequestDto>> GetTotalRequest(PredictRequestFilter filter)
        {
            return _modelService.GetTotalRequest(filter);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Request, gAMSProCorePermissions.Action.Create)]
        public Task<PagedResultDto<LocationEntity>> GetSuggestionLocation(SuggestLocationFilter filter)
        {
            return _modelService.GetSuggestionLocation(filter);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Request, gAMSProCorePermissions.Action.Create)]
        public Task<PagedResultDto<EmployeeEntity>> GetSuggestionEmployee(SuggestEmployeeFilter filter)
        {
            return _modelService.GetSuggestionEmployee(filter);
        }
        #endregion
    }
}
