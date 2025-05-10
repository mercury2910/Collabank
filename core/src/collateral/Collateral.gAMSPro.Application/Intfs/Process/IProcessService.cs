using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Process.Dto;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Process
{
    public interface IProcessService : IApplicationService
    {
        Task<PagedResultDto<GetProcessDto>> GetProcessListFilter(ProcessListFilterDto processFilter);
        Task<ProcessEntity> GetProcessEntityById(int id);
        Task<GetProcessDto> GetProcessById(int processId);
        Task<List<GetProcessDto>> GetProcessByIds(List<int> processIds);
        Task<List<GetProcessDto>> GetProcessByReqId(int reqId);
        Task<ResultDto> CreateProcesses(List<CreateProcessDto> inputs);
        Task<ResultDto> UpdateProcess(List<UpdateProcessDto> inputs);
        Task<ResultDto> DeleteProcessByIds(List<int> ids);
    }
}
