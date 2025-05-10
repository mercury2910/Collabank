using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.Reports.Dto
{
    public class ReportSLAFilter
    {
        public int? ExecEmployeeId { get; set; }
        public int? ClusterId { get; set; }

        [Required]
        public int ComparisonYear { get; set; }

        [Required]
        public int ReportYear { get; set; }
    }
}
