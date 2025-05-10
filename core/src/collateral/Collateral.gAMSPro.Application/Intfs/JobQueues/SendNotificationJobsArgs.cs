using Collateral.gAMSPro.Consts;

namespace Collateral.gAMSPro.JobQueues
{
    public class SendNotificationJobsArgs
    {
        public int ProcessId { get; set; }
        public NotificationType NotificationType { get; set; }
    }
}
