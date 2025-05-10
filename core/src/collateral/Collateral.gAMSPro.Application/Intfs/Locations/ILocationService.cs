using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Locations.Dto;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Locations
{
    public interface ILocationService : IApplicationService
    {
        Task<List<LocationEntity>> GetAllLocation();
        Task<LocationEntity> GetLocationById(int id);
        Task<List<string>> GetLocationNameList();
        Task<PagedResultDto<LocationEntity>> GetLocationListFilter(LocationFilterDto input);
        Task<ResultDto> CreateLocation(CreateLocationDto input);
        Task<ResultDto> UpdateLocation(UpdateLocationDto input);
        Task<ResultDto> DeleteLocationById(int id);
        Task<ResultDto> ApproveLocation(int id);
    }
}