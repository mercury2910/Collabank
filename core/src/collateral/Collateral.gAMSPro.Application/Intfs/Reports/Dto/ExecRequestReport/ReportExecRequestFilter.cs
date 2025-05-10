using System;
using System.ComponentModel.DataAnnotations;
using static Collateral.gAMSPro.Consts.ReportConsts;

namespace Collateral.gAMSPro.Reports.Dto
{
    public class ReportExecRequestFilter
    {
        [Required]
        public ExecRequestReportType ReportType { get; set; }

        public int? StatusId { get; set; }
        public int? ReqUnitId { get; set; }
        public int? ExecUnitId { get; set; }
        public int? ExecEmployeeId { get; set; }
        public DateTime? ExecTimeMin { get; set; }
        public DateTime? ExecTimeMax { get; set; }
    }
}
