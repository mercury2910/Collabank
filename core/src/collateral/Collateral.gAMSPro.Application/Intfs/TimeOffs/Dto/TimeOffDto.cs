using Newtonsoft.Json;

namespace Collateral.gAMSPro.TimeOffs.Dto
{
    public class TimeOffDto: TimeOffEntity
    {
        public string EmployeeCode { get; set; }

        [JsonIgnore]
        public int TotalCount { get; set; }
    }
}
