using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Collateral.gAMSPro.ProcessHistory.Dto
{
    public class GetProcessHistoryDto
    {
        public int Id { get; set; }
        public int ProcessId { get; set; }
        public string ReqTypeName { get; set; }
        public string LocationName { get; set; }
        public string Address { get; set; }
        public string Coordinates { get; set; }
        public string ExecEmployeeName { get; set; }
        public string UpdaterName { get; set; }
        public string StepName { get; set; }
        public string PreStatusName { get; set; }
        public string PostStatusName { get; set; }
        public string ActionName { get; set; }
        public DateTime ExecTime { get; set; }
        public DateTime RequiredCompletionTime { get; set; }
        public string Position { get; set; }
        public string ReasonName { get; set; }
        public string ReasonContent { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime? LastModificationTime { get; set; }
        public List<string> Images { get; set; }

        [JsonIgnore]
        public int TotalCount { get; set; }
    }
}
