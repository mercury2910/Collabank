namespace Collateral.gAMSPro.Dtos.Dto
{
    public class SLADto
    {
        public int JanuarySLA { get; set; }
        public int FebruarySLA { get; set; }
        public int MarchSLA { get; set; }
        public int AprilSLA { get; set; }
        public int MaySLA { get; set; }
        public int JuneSLA { get; set; }
        public int JulySLA { get; set; }
        public int AugustSLA { get; set; }
        public int SeptemberSLA { get; set; }
        public int OctoberSLA { get; set; }
        public int NovemberSLA { get; set; }
        public int DecemberSLA { get; set; }
        public int SLACompYear { get; set; }
        public string ClusterName { get; set; }
    }

    public class SLAClusterDto : SLADto {}

    public class SLAEmpDto : SLADto
    {
        public string ExecEmpName { get; set; }
    }
}
