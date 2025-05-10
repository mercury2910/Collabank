using Collateral.gAMSPro.Utils;

namespace Collateral.gAMSPro.Exceptions
{
    public static class ProcessErrors
    {
        public static readonly Error GetFailure = new("Processs.GetFailure", "Can't get process.");
        public static readonly Error InsertFailure = new("Processs.InsertFailure", "Can't create process.");
        public static readonly Error UpdateFailure = new("Processs.UpdateFailure", "Can't update process.");
        public static readonly Error DeleteFailure = new("Processs.DeleteFailure", "Can't delete process.");
        public static readonly Error ApproveFailure = new("Processs.ApproveFailure", "Can't approve process.");
        public static readonly Error NotExist = new("Processs.NotExist", "This process is not exist.");
        public static readonly Error InsertForUniqueRequest = new("Processs.InsertForUniqueRequest", "You can only insert processes for the same request.");
        public static readonly Error UpdateProgressFailure = new("Processs.UpdateProgressFailure", "Can't update progress for this process.");
        public static readonly Error DistributeFailure = new("Processs.DistributeFailure", "This process can not distribute.");
        public static readonly Error CancelDistributeFailure = new("Processs.CancelDistributeFailure", "This process can not cancel distribute.");
        public static readonly Error NotDistribute = new("Processs.NotDistribute", "This process is not distributed.");
    }
}
