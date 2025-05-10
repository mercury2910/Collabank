using Collateral.gAMSPro.ModelHelpers;
using Newtonsoft.Json;
using System;

namespace Collateral.gAMSPro.Actions.Dto
{
    /// <summary>
    /// <see cref="Collateral.gAMSPro.Models.TSDB_ACTION"/>
    /// </summary>

    public class ActionEntity: IAuditDto
    {
        public int Id { get; set; }
        public string ActionCode { get; set; }
        public string ActionName { get; set; }
        public bool RequiredReason { get; set; }
        public string Result { get; set; }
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

        public static implicit operator ActionEntity(Models.TSDB_ACTION v)
        {
            throw new NotImplementedException();
        }
    }
}
