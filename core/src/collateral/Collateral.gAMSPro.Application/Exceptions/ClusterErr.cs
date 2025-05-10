using Collateral.gAMSPro.Utils;

namespace Collateral.gAMSPro.Exceptions
{
    public static class ClusterErrors
    {
        public static readonly Error GetFailure = new("Clusters.GetFailure", "Can't get cluster.");
        public static readonly Error InsertFailure = new("Clusters.InsertFailure", "Can't create cluster.");
        public static readonly Error UpdateFailure = new("Clusters.UpdateFailure", "Can't update cluster.");
        public static readonly Error DeleteFailure = new("Clusters.DeleteFailure", "Can't delete cluster.");
        public static readonly Error ApproveFailure = new("Clusters.ApproveFailure", "Can't approve cluster.");
        public static readonly Error NotExist = new("Clusters.NotExist", "This cluster is not exist.");
    }
}
