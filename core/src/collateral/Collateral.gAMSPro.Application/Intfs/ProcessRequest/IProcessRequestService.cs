using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.ProcessHistory.Dto;
using Collateral.gAMSPro.ProcessRequests.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.ProcessRequests
{
    public interface IProcessRequestService : IApplicationService
    {
        Task<List<NumberOfRequestDto>> GetProcessRequestNumber(string username, string access);
        Task<List<GetProcessRequestHistoryDto>> GetHistoryByProcessId(int processId);
        Task<GetProcessRequestDto> GetProcessRequestById(int id, string role);
        Task<PagedResultDto<ProcessRequestListDto>> GetProcessRequestListFilter(GetProcessRequestListFilterDto processRequestFilter);
    }
}
