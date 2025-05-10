using Newtonsoft.Json;

namespace Collateral.gAMSPro.Reasons.Dto
{
    public class ReasonDto: ReasonEntity
    {
        public string ActionName { get; set; }

        [JsonIgnore]
        public int TotalCount { get; set; }
    }
}
