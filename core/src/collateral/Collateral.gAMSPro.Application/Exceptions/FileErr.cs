using Collateral.gAMSPro.Utils;

namespace Collateral.gAMSPro.Exceptions
{
    public static class FileErrors
    {
        public static readonly Error GetFailure = new("Files.GetFailure", "Can't get file.");
        public static readonly Error InsertFailure = new("Files.InsertFailure", "Can't create file.");
        public static readonly Error UpdateFailure = new("Files.UpdateFailure", "Can't update file.");
        public static readonly Error DeleteFailure = new("Files.DeleteFailure", "Can't delete file.");
        public static readonly Error ApproveFailure = new("Files.ApproveFailure", "Can't approve file.");
        public static readonly Error NotExist = new("Files.NotExist", "This file is not exist.");
    }
}
