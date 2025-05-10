using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic;
using Collateral.gAMSPro.MLModels;
using Collateral.gAMSPro.MLModel.Dto;
using Collateral.gAMSPro.Locations.Dto;
using Collateral.gAMSPro.Employee.Dto;
using Abp.Application.Services.Dto;

namespace Collateral.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]

    public class MLModelController : CollateralControllerBase
    {
        private readonly IMLModelAppService _modelAppService;
        public MLModelController(IMLModelAppService modelAppService)
        {
            _modelAppService = modelAppService;
        }

        [HttpPost]
        public Task<List<PredictRequestDto>> GetTotalRequest([FromBody] PredictRequestFilter filter)
        {
            return _modelAppService.GetTotalRequest(filter);
        }

        [HttpPost]
        public Task<PagedResultDto<LocationEntity>> GetSuggestionLocation([FromBody] SuggestLocationFilter filter)
        {
            return _modelAppService.GetSuggestionLocation(filter);
        }

        [HttpPost]
        public Task<PagedResultDto<EmployeeEntity>> GetSuggestionEmployee([FromBody] SuggestEmployeeFilter filter)
        {
            return _modelAppService.GetSuggestionEmployee(filter);
        }
    }
}
