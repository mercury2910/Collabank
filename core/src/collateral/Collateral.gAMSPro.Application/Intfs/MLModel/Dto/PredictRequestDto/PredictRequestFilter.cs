namespace Collateral.gAMSPro.MLModel.Dto
{
    public class PredictRequestFilter
    {
        public int Year { get; set; }
        public int ClusterId { get; set; }
        public int? ReqTypeId { get; set; }
    }
}
