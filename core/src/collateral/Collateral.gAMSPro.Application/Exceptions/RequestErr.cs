using Collateral.gAMSPro.Utils;

namespace Collateral.gAMSPro.Exceptions
{
    public static class RequestErrors
    {
        public static readonly Error GetFailure = new("Requests.GetFailure", "Can't get request.");
        public static readonly Error InsertFailure = new("Requests.InsertFailure", "Can't create request.");
        public static readonly Error UpdateFailure = new("Requests.UpdateFailure", "Can't update request.");
        public static readonly Error DeleteFailure = new("Requests.DeleteFailure", "Can't delete request.");
        public static readonly Error ApproveFailure = new("Requests.ApproveFailure", "Can't approve request.");
        public static readonly Error NotExist = new("Requests.NotExist", "This request is not exist.");
        public static readonly Error DistributeFailure = new("Requests.DistributeFailure", "Can't distribute request.");
    }
}
