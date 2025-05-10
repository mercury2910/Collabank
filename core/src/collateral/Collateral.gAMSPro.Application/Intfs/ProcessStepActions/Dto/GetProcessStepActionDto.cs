using Newtonsoft.Json;

namespace Collateral.gAMSPro.ProcessStepActions.Dto
{
    public class GetProcessStepActionDto: ProcessStepActionEntity
    {
        public string StepName { get; set; }
        public string StatusName { get; set; }
        public string ActionName { get; set; }
        public string PostStatusName { get; set; }

        [JsonIgnore]
        public int TotalCount { get; set; }
    }
}
