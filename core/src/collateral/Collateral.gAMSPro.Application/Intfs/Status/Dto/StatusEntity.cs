using Collateral.gAMSPro.ModelHelpers;
using Newtonsoft.Json;
using System;

namespace Collateral.gAMSPro.Status.Dto
{
    /// <summary>
    /// <see cref="Collateral.gAMSPro.Models.TSDB_STATUS"/>
    /// </summary>

    public class StatusEntity : IAuditDto
    {
        public int Id { get; set; }
        public string StatusCode { get; set; }
        public string StatusName { get; set; }
        public string StatusRack { get; set; }
        public string Notes { get; set; }
        public string RecordStatus { get; set; }
        public string MakerId { get; set; }
        public string AuthStatus { get; set; }
        public string CheckerId { get; set; }
        public DateTime? ApprovalTime { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime? LastModificationTime { get; set; }

        [JsonIgnore]
        public int TotalCount { get; set; }
    }
}
