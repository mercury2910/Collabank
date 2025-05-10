using System.Collections.Generic;

namespace Collateral.gAMSPro.Consts
{
    public static class ReportConsts
    {
        public static readonly List<string> SUBHEADERS = new() { "STT", "Cụm TSĐB", "Tổng" };
        public enum ExecRequestReportType
        {
            Cluster, 
            ExecUnit,
            ExecEmployee
        }
    }
}
