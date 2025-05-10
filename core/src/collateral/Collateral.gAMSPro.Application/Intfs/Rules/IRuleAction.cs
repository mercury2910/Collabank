using Abp.Application.Services;
using Collateral.gAMSPro.Process.Dto;
using Collateral.gAMSPro.ProcessStepActions.Dto;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Rules
{
    public interface IRuleAction : IApplicationService
    {
        Task HandleStatus(ProcessEntity process, ProcessStepActionEntity processStepAction, HandleProcessDto input);
        Task HandleInformation(ProcessEntity process, ProcessStepActionEntity processStepAction, HandleProcessDto input);
        Task HandleStep(ProcessEntity process, ProcessStepActionEntity processStepAction, HandleProcessDto input);
        Task HandleProcessCompletion(ProcessEntity process, ProcessStepActionEntity processStepAction, HandleProcessDto input);
        Task HandleRequestCompletion(ProcessEntity process, ProcessStepActionEntity processStepAction, HandleProcessDto input);
        Task HandleReDistribution(ProcessEntity process, ProcessStepActionEntity processStepAction, HandleProcessDto input);
    }
}
