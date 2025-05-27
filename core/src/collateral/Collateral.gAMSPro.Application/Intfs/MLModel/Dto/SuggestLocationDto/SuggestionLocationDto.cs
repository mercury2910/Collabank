namespace Collateral.gAMSPro.MLModel.Dto
{
    public class SuggestLocationDto
    {
        public int LocationId { get; set; }

        public int RequestExec { get; set; }
        public int CompletedRequest { get; set; }
        public int CompletedReqType { get; set; }
        public string LocationCordinates { get; set; }
        public string UnitCordinates { get; set; }
        public double AvgTime { get; set; }
    }
}
