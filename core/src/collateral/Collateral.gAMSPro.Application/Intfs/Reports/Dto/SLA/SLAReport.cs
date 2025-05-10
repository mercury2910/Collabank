using System.Collections.Generic;

namespace Collateral.gAMSPro.Reports.Report
{
    public class SLAReport
    {
        public Dictionary<int, int> SLAMonths {  get; set; }
        public int SLACompYear { get; set; }
        public string ClusterName { get; set; }
    }

    public class SLAClusterReport : SLAReport { }

    public class SLAEmpReport : SLAReport
    {
        public string ExecEmpName { get; set; }
    }
}
