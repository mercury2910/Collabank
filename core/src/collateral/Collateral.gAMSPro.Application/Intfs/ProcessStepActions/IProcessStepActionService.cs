using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.ProcessStepActions.Dto;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.ProcessStepActions
{
    public interface IProcessStepActionService : IApplicationService
    {
        Task<List<ProcessStepActionEntity>> GetProcessStepActionByStepId(int stepId);
        Task<bool> IsActionInProcessStep(int? actionId, int? processStepId);
        Task<PagedResultDto<GetProcessStepActionDto>> GetProcessStepActionListFilter(ProcessStepActionFilterDto processStepActionFilter);
        Task<ResultDto> CreateProcessStepActions(List<CreateProcessStepActionDto> inputs);
        Task<ResultDto> UpdateProcessStepActions(List<UpdateProcessStepActionDto> inputs);
        Task<ResultDto> DeleteProcessStepActionsByIds(List<int> ids);
    }
}
