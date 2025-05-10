using System;
using System.Collections.Generic;
using System.Linq;

namespace Collateral.gAMSPro.ProcessHistory.Dto
{
    public class GetProcessRequestHistoryDto
    {
        public string StepName { get; set; }
        public string StatusName { get; set; }
        public List<History> Histories { get; set; }
    }

    public class History
    {
        public int Id { get; set; }
        public string LocationName { get; set; }
        public string Address { get; set; }
        public string Coordinates { get; set; }
        public string ExecEmployeeName { get; set; }
        public string ReqUnitName { get; set; }
        public string ExecUnitName { get; set; }
        public string PreStatusName { get; set; }
        public string PostStatusName { get; set; }
        public string ActionName { get; set; }
        public DateTime ExecTime { get; set; }
        public DateTime RequiredCompletionTime { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime? LastModificationTime { get; set; }
    }
}

