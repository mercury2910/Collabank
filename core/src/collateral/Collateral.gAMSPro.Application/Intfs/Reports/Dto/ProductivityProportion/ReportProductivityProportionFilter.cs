using System;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.Reports.Dto
{
    public class ReportProductivityProportionFilter
    {
        [Required]
        public int ReportYear {  get; set; }

        [Required]
        public int ReportMonth { get; set; }

        [Required]
        public int ComparisonYear { get; set; }

        public int? ExecEmployeeId { get; set; }

        public int? ClusterId { get; set; }
        public DateTime? ExecTimeMin { get; set; }
        public DateTime? ExecTimeMax { get; set; }
    }
}
