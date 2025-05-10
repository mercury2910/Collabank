using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.ProcessHistory.Dto;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.ProcessHistory
{
    public interface IProcessHistoryAppService : IApplicationService
    {
        Task<PagedResultDto<GetProcessHistoryDto>> GetProcessHistoryListFilter(ProcessHistoryFilterDto processHistoryFilter);
    }
}
