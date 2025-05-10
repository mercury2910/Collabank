using Collateral.gAMSPro.ModelHelpers;
using System;
using System.Collections.Generic;

namespace Collateral.gAMSPro.Requests.Dto
{
    public class RequestEntity: IAuditDto
    {
        public int Id { get; set; }
        public string ReqCode { get; set; }
        public int ReqUnitId { get; set; }
        public int RecordManagerId { get; set; }
        public int ExecUnitId { get; set; }
        public DateTime ReceivingTime { get; set; }
        public int ProgressId { get; set; }
        public string Collateral { get; set; }
        public string ExecArea { get; set; }
        public string Customer { get; set; }
        public string PhoneNumber { get; set; }
        public List<int> ReqTypeOrder { get; set; } // This will be stored as JSON
        public string Notes { get; set; }
        public string AttachedFileId { get; set; }
        public string State { get; set; }
        public bool IsDistributed { get; set; }
        public bool IsExpired { get; set; }
        public bool IsCompleted { get; set; }
        public string RecordStatus { get; set; }
        public string MakerId { get; set; }
        public string AuthStatus { get; set; }
        public string CheckerId { get; set; }
        public DateTime? ApprovalTime { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime? LastModificationTime { get; set; }
    }
}
