using static Collateral.gAMSPro.CoreModule.Consts.JobQueueConst;

namespace Collateral.gAMSPro.Intfs.JobQueues
{
    public class ExpirationCheckJobsArgs
    {
        public int ProcessId { get; set; }
        public int RequestId { get; set; }
        public ExpirationCheckType ExpirationCheckType { get; set; }
    }
}
