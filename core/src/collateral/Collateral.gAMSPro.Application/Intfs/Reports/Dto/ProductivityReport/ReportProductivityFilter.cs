using System;

namespace Collateral.gAMSPro.Reports.Dto
{
    public class ReportProductivityFilter
    {
        public int? ExecEmployeeId { get; set; }
        public int? ClusterId { get; set; }
        public DateTime? ExecTimeMin { get; set; }
        public DateTime? ExecTimeMax { get; set; }
    }
}
