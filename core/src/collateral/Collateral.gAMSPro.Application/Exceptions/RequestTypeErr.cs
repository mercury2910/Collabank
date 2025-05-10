using Collateral.gAMSPro.Utils;

namespace Collateral.gAMSPro.Exceptions
{
    public static class RequestTypeErrors
    {
        public static readonly Error GetFailure = new("RequestTypes.GetFailure", "Can't get action.");
        public static readonly Error InsertFailure = new("RequestTypes.InsertFailure", "Can't create request type.");
        public static readonly Error UpdateFailure = new("RequestTypes.UpdateFailure", "Can't update request type.");
        public static readonly Error DeleteFailure = new("RequestTypes.DeleteFailure", "Can't delete request type.");
        public static readonly Error ApproveFailure = new("RequestTypes.ApproveFailure", "Can't approve request type.");
        public static readonly Error NotExist = new("RequestTypes.NotExist", "This request type is not exist.");
        public static readonly Error InvalidSteps = new("RequestTypes.InvalidSteps", "Processing steps can not overlap.");
    }
}
