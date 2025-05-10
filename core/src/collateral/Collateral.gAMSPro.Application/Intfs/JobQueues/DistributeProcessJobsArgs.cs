using Collateral.gAMSPro.Consts;

namespace Collateral.gAMSPro.JobQueues
{
    public class DistributeProcessJobsArgs
    {
        public int ProcessId { get; set; }
        public DistributionType DistributionType { get; set; }
    }
}
