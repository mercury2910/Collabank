using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Status.Dto;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Status
{
    public interface IStatusAppService : IApplicationService
    {
        Task<StatusEntity> GetStatusById(int id);
        Task<List<string>> GetStatusNameList();
        Task<PagedResultDto<StatusEntity>> GetStatusListFilter(StatusListFilterDto input);
        Task<ResultDto> CreateStatus(CreateStatusDto input);
        Task<ResultDto> UpdateStatus(UpdateStatusDto input);
        Task<ResultDto> DeleteStatusById(int id);
        Task<ResultDto> ApproveStatus(int id);
    }
}