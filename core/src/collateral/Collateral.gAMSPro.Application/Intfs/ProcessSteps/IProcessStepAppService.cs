using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.ProcessSteps.Dto;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.ProcessSteps
{
    public interface IProcessStepAppService : IApplicationService
    {
        Task<ProcessStepDto> GetProcessStepById(int id);
        Task<PagedResultDto<ProcessStepDto>> GetProcessStepListFilter(ProcessStepFilterDto input);
        Task<List<string>> GetProcessStepNameList();
        Task<ResultDto> CreateProcessStep(CreateProcessStepDto input);
        Task<ResultDto> UpdateProcessStep(UpdateProcessStepDto input);
        Task<ResultDto> DeleteProcessStepById(int id);
        Task<ResultDto> ApproveProcessStep(int id);
    }
}