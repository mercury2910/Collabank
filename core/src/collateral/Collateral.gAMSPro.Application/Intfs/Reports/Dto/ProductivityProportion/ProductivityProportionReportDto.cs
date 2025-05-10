namespace Collateral.gAMSPro.Reports.Dto
{
    public class ProdPropReport
    {
        public int TotalCountCompYear { get; set; }
        public int TotalCountReportMonthComp { get; set; }
        public int TotalCountReportMonthPrev { get; set; }
        public int TotalCountReportMonth { get; set; }
        public string ClusterName { get; set; }
    }

    public class ProdPropClusterReport : ProdPropReport { }

    public class ProdPropEmpReport : ProdPropReport
    {
        public string ExecEmpName { get; set; }
    }
}
