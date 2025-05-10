using System.Collections.Generic;
using Collateral.gAMSPro.Actions.Dto;
using Collateral.gAMSPro.ProcessSteps.Dto;

namespace Collateral.gAMSPro.ProcessRequests.Dto
{
    public class GetProcessRequestDto
    {
        public ProcessRequestDto Request { get; set; }
        public GetProcessStepDto Progress { get; set; }
        public List<GetActionDto> Actions { get; set; }
        public GetProcessRequestDto (ProcessRequestDto request, GetProcessStepDto progress , List<GetActionDto> actions)
        {
            Request = request;
            Progress = progress;
            Actions = actions;
        }
    }
}



