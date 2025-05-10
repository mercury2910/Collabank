using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.ProcessHistory.Dto;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.ProcessHistory
{
    public interface IProcessHistoryService : IApplicationService
    {
        Task<List<GetProcessRequestHistoryDto>> GetHistoryByProcessId(int processId);
        Task<PagedResultDto<GetProcessHistoryDto>> GetProcessHistoryListFilter(ProcessHistoryFilterDto processHistoryFilter);
        Task<ResultDto> CreateProcessHistory(CreateProcessHistoryDto input);
    }
}
