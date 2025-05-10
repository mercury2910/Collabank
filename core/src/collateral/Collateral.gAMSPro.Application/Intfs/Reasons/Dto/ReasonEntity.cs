using Collateral.gAMSPro.ModelHelpers;
using System;

namespace Collateral.gAMSPro.Reasons.Dto
{
    /// <summary>
    /// <see cref="Collateral.gAMSPro.Models.TSDB_REASON"/>
    /// </summary>

    public class ReasonEntity : IAuditDto
    {
        public int Id { get; set; }
        public string ReasonName { get; set; }
        public int ActionId { get; set; }
        public string Notes { get; set; }
        public string RecordStatus { get; set; }
        public string MakerId { get; set; }
        public string AuthStatus { get; set; }
        public string CheckerId { get; set; }
        public DateTime? ApprovalTime { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime? LastModificationTime { get; set; }
    }
}
