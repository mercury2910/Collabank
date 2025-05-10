using Collateral.gAMSPro.Utils;

namespace Collateral.gAMSPro.Exceptions
{
    public static class ProcessStepActionErrors
    {
        public static readonly Error GetFailure = new("ProcessStepActions.GetFailure", "Can't get process step action.");
        public static readonly Error InsertFailure = new("ProcessStepActions.InsertFailure", "Can't create process step action.");
        public static readonly Error UpdateFailure = new("ProcessStepActions.UpdateFailure", "Can't update process step action.");
        public static readonly Error DeleteFailure = new("ProcessStepActions.DeleteFailure", "Can't delete process step action.");
        public static readonly Error ApproveFailure = new("ProcessStepActions.ApproveFailure", "Can't approve process step action.");
        public static readonly Error NotExist = new("ProcessStepActions.NotExist", "This process step action is not exist.");
    }
}
