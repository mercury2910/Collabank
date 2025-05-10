namespace Collateral.gAMSPro.Process.Dto
{
    public class DistributeProcessDto
    {
        public int Id { get; set; }
        public int ReqId { get; set; }
        public int? ProgressId { get; set; }
        public string ReqTypeName { get; set; }
        public string StatusRack { get; set; }
        public int? StatusId { get; set; }
        public string State { get; set; }
        public string Username { get; set; }
    }
}
