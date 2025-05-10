namespace Collateral.gAMSPro.MLModel.Dto
{
    public class SuggestEmployeeDto
    {
        public int EmployeeId { get; set; }
        public int RequestExec { get; set; }
        public int CompletedRequest { get; set; }
        public int CompletedReqType { get; set; }
        public double AvgTime { get; set; }
    }
}
