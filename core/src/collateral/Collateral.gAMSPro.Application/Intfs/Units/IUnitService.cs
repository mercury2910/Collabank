using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Units.Dto;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Units
{
    public interface IUnitService : IApplicationService
    {
        Task<List<UnitEntity>> GetUnitsByClusterId(int clusterId);
        Task<List<string>> GetUnitNameList();
        Task<PagedResultDto<GetUnitDto>> GetUnitListFilter(UnitListFilterDto unitFilter);
        Task<ResultDto> CreateUnit(CreateUnitDto input);
        Task<ResultDto> UpdateUnit(UpdateUnitDto input);
        Task<ResultDto> DeleteUnitById(int id);
        Task<ResultDto> ApproveUnit(int id);
    }
}
