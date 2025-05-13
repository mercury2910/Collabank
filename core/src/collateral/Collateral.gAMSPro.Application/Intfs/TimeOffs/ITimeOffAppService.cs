using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.TimeOffs.Dto;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.TimeOffs
{
    public interface ITimeOffAppService : IApplicationService
    {
        Task<TimeOffDto> GetTimeOffById(int id);
        // Task<List<GetTimeOffDto>> GetTimeOffByEmployeeId(int employeeId);
        Task<PagedResultDto<TimeOffDto>> GetTimeOffListFilter(TimeOffListFilterDto input);
        Task<ResultDto> CreateTimeOff(CreateTimeOffDto input);
        Task<ResultDto> UpdateTimeOff(UpdateTimeOffDto input);
        Task<ResultDto> DeleteTimeOffById(int id);
        Task<ResultDto> ApproveTimeOff(int id);
    }
}