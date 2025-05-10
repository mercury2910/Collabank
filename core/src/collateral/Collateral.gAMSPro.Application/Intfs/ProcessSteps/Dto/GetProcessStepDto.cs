namespace Collateral.gAMSPro.ProcessSteps.Dto
{
    public class GetProcessStepDto
    {
        public int Id { get; set; }
        public string StepCode { get; set; }
        public string StepName { get; set; }
        public int InitialStatusId { get; set; }
        public bool RequiredImage { get; set; }
        public bool RequiredPosition { get; set; }
        public int? AllowableRadius { get; set; }
        public bool RequiredCommit { get; set; }
    }
}
