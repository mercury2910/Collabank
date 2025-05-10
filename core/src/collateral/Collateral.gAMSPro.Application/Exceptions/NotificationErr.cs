using Collateral.gAMSPro.Utils;

namespace Collateral.gAMSPro.Exceptions
{
    public static class NotificationErrors
    {
        public static readonly Error GetFailure = new("Notifications.GetFailure", "Can't get notification.");
        public static readonly Error InsertFailure = new("Notifications.InsertFailure", "Can't create notification.");
        public static readonly Error UpdateFailure = new("Notifications.UpdateFailure", "Can't update notification.");
        public static readonly Error DeleteFailure = new("Notifications.DeleteFailure", "Can't delete notification.");
        public static readonly Error ApproveFailure = new("Notifications.ApproveFailure", "Can't approve notification.");
        public static readonly Error NotExist = new("Notifications.NotExist", "This notification is not exist.");
    }
}
