using Collateral.gAMSPro.ModelHelpers;
using System;

namespace Collateral.gAMSPro.UnitClusters.Dto
{
    /// <summary>
    /// <see cref="Collateral.gAMSPro.Models.TSDB_UNIT_CLUSTER"/>
    /// </summary>
    public class UnitClusterEntity: IAuditDto
    {
        public int Id { get; set; }
        public int UnitId { get; set; }
        public int ClusterId { get; set; }
        public string RecordStatus { get; set; }
        public string MakerId { get; set; }
        public string AuthStatus { get; set; }
        public string CheckerId { get; set; }
        public DateTime? ApprovalTime { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime? LastModificationTime { get; set; }
    }
}
