using Newtonsoft.Json;
using System;

namespace Collateral.gAMSPro.Requests.Dto
{
    public class GetRequestDto : RequestEntity
    {
        public string ReqUnitName { get; set; }
        public string RecordManagerName { get; set; }
        public string ExecEmployeeName { get; set; }
        public string ReqTypeName { get; set; }
        public string ExecUnitName { get; set; }
        public string ProgressName { get; set; }
        public string StatusName { get; set; }
        public string StatusRack { get; set; }
        public DateTime ExecTime { get; set; }
        public DateTime RequiredCompletionTime { get; set; }
        public new string ReqTypeOrder { get; set; }

        [JsonIgnore]
        public int? TotalCount { get; set; }
    }
}
