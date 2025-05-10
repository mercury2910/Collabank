using System;

namespace Collateral.gAMSPro.Process.Dto
{
    public class ProcessEntity
    {
        public int Id { get; set; }
        public int ReqId { get; set; }
        public int ReqTypeId { get; set; }
        public int LocationId { get; set; }
        public int ExecEmployeeId { get; set; }
        public int ExecUnitId { get; set; }
        public int? ProgressId { get; set; }
        public int? StatusId { get; set; }
        public DateTime? ExecTime { get; set; }
        public DateTime? RequiredCompletionTime { get; set; }
        public string State { get; set; }
        public bool IsDistributed { get; set; }
        public bool IsExpired { get; set; }
        public bool IsCompleted { get; set; }
        public string RecordStatus { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime? LastModificationTime { get; set; }
    }
}
