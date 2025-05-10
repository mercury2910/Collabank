using Newtonsoft.Json;
using System;

namespace Collateral.gAMSPro.ProcessRequests.Dto
{
    public class ProcessRequestListDto
    {
        public int Id { get; set; }
        public string ReqCode { get; set; }
        public string StatusRack { get; set; }
        public string StatusName { get; set; }
        public string ReqTypeName { get; set; }
        public string Customer { get; set; }
        public string ReqUnitName { get; set; }
        public string ProgressName { get; set; }
        public DateTime ReceivingTime { get; set; }
        public DateTime ExecTime { get; set; }
        public DateTime RequiredCompletionTime { get; set; }
        public bool DisplayPeriod { get; set; } = true;

        [JsonIgnore]
        public int TotalCount { get; set; }
    }
}
