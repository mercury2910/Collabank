namespace Collateral.gAMSPro.MLModel.Dto
{
    public class MLLocationRequest
    {
        public int LocationId { get; set; }

        public int RequestExec {  get; set; }
        public double Distance { get; set; }
        public int CompletedRequest { get; set; }
        public int CompletedReqType { get; set; }
        public double AvgTime { get; set; }
    }
}
