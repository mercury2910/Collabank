using Newtonsoft.Json;

namespace Collateral.gAMSPro.ProcessStepRequestTypes.Dto
{
    public class GetProcessStepRequestTypeDto : ProcessStepRequestTypeEntity
    {
        public string StepName { get; set; }
        public string ReqTypeName { get; set; }

        [JsonIgnore]
        public int TotalCount { get; set; }
    }
}
