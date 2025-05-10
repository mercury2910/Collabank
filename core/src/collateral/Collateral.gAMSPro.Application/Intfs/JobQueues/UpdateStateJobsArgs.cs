using static Collateral.gAMSPro.CoreModule.Consts.JobQueueConst;

namespace Collateral.gAMSPro.Intfs.JobQueues
{
    public class UpdateStateJobsArgs
    {
        public int ProcessId { get; set; }
        public int RequestId { get; set; }
        public UpdateStateType UpdateStateType { get; set; }
    }
}
