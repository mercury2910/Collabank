using Collateral.gAMSPro.Utils;

namespace Collateral.gAMSPro.Exceptions
{
    public static class ActionErrors
    {
        public static readonly Error GetFailure = new("Actions.GetFailure", "Can't get action.");
        public static readonly Error InsertFailure = new("Actions.InsertFailure", "Can't create action.");
        public static readonly Error UpdateFailure = new("Actions.UpdateFailure", "Can't update action.");
        public static readonly Error DeleteFailure = new("Actions.DeleteFailure", "Can't delete action.");
        public static readonly Error ApproveFailure = new("Actions.ApproveFailure", "Can't approve action.");
        public static readonly Error NotExist = new ("Actions.NotExist", "This action is not exist.");
    }
}
