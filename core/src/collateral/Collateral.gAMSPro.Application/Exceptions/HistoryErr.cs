using Collateral.gAMSPro.Utils;

namespace Collateral.gAMSPro.Exceptions
{
    public static class HistoryErrors
    {
        public static readonly Error GetFailure = new("Historys.GetFailure", "Can't get history.");
        public static readonly Error InsertFailure = new("Historys.InsertFailure", "Can't create history.");
        public static readonly Error UpdateFailure = new("Historys.UpdateFailure", "Can't update history.");
        public static readonly Error DeleteFailure = new("Historys.DeleteFailure", "Can't delete history.");
        public static readonly Error ApproveFailure = new("Historys.ApproveFailure", "Can't approve history.");
        public static readonly Error NotExist = new("Historys.NotExist", "This history is not exist.");
    }
}
