namespace Collateral.gAMSPro.MLModel.Dto
{
    public class PredictRequestDto
    {
        public int Month {  get; set; }
        public int Year { get; set; }
        public int NumsRequest { get; set; }
        public int ClusterId { get; set; }
        public bool IsPredicted { get; set; }  
    }
}
