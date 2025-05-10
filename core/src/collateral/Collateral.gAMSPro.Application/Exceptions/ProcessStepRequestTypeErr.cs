using Collateral.gAMSPro.Utils;

namespace Collateral.gAMSPro.Exceptions
{
    public static class ProcessStepRequestTypeErrors
    {
        public static readonly Error GetFailure = new("ProcessStepRequestTypes.GetFailure", "Can't get process step request type.");
        public static readonly Error InsertFailure = new("ProcessStepRequestTypes.InsertFailure", "Can't create process step request type.");
        public static readonly Error UpdateFailure = new("ProcessStepRequestTypes.UpdateFailure", "Can't update process step request type.");
        public static readonly Error DeleteFailure = new("ProcessStepRequestTypes.DeleteFailure", "Can't delete process step request type.");
        public static readonly Error ApproveFailure = new("ProcessStepRequestTypes.ApproveFailure", "Can't approve process step request type.");
        public static readonly Error NotExist = new("ProcessStepRequestTypes.NotExist", "This process step request type is not exist.");
        public static readonly Error UpdateExecTimeFailure = new("ProcessStepRequestTypes.UpdateExecTimeFailure", "Can't update execution time.");
    }
}
