using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Process.Dto;
using Collateral.gAMSPro.ProcessHistory.Dto;
using Collateral.gAMSPro.ProcessRequests.Dto;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.ProcessRequests
{
    public interface IProcessRequestAppService : IApplicationService
    {
        Task<List<NumberOfRequestDto>> GetProcessRequestNumber();
        Task<GetProcessRequestDto> GetProcessRequestById(int id);
        Task<List<GetProcessRequestHistoryDto>> GetHistoryByProcessId(int processId);
        Task<PagedResultDto<ProcessRequestListDto>> GetProcessRequestListFilter(ProcessRequestFilterDto processRequestFilter);
        Task<ResultDto> HandleRequest(HandleProcessDto input);
    }
}
