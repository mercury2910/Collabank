using System;
using System.Collections.Generic;

namespace Collateral.gAMSPro.Reports.Dto
{
    public class ClusterReport
    {
        public int TotalCount { get; set; }
        public string ClusterName { get; set; }
        public Dictionary<Tuple<string, string>, int> ReqTypeNums { get; set; }
    }

    public class ExecUnitReport : ClusterReport
    {
        public string ExecUnitName { get; set; }
    }

    public class EmployeeReport : ClusterReport
    {
        public string ExecEmployeeName { get; set; }
    }
}
