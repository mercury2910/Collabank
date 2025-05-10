namespace Collateral.gAMSPro.ProcessStepRequestTypes.Dto
{
    public interface IProcessStepRequestType
    {
        int StepId { get; set; }
        int ReqTypeId { get; set; }
        int? TimeInProvince { get; set; }
        int? TimeOutProvince { get; set; }
    }
}
