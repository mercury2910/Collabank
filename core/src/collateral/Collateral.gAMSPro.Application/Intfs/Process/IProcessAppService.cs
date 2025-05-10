using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Process.Dto;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Process
{
    public interface IProcessAppService : IApplicationService
    {
        Task<PagedResultDto<GetProcessDto>> GetProcessListFilter(ProcessListFilterDto processFilter);
        Task<ResultDto> CreateProcesses(List<CreateProcessDto> inputs);
        Task<ResultDto> UpdateProcess(List<UpdateProcessDto> inputs);
        Task<ResultDto> DeleteProcessByIds(List<int> ids);
        Task<ResultDto> HandleProcess(HandleProcessDto input);
        Task<ResultDto> DistributeProcesses(List<int> processIds);
        Task<ResultDto> CancelDistributeProcesses(List<int> processIds);
    }
}
