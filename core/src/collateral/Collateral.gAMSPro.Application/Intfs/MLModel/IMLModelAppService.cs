using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Locations.Dto;
using Collateral.gAMSPro.Employee.Dto;
using Collateral.gAMSPro.MLModel.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.MLModels
{
    public interface IMLModelAppService : IApplicationService
    {
        Task<List<PredictRequestDto>> GetTotalRequest(PredictRequestFilter filter);
        Task<PagedResultDto<LocationEntity>> GetSuggestionLocation(SuggestLocationFilter filter);
        Task<PagedResultDto<EmployeeEntity>> GetSuggestionEmployee(SuggestEmployeeFilter filter);
    }
}