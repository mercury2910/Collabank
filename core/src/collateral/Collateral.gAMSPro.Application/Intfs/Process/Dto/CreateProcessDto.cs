using Abp.Domain.Entities.Auditing;
using Collateral.gAMSPro.Utils;
using Newtonsoft.Json;
using System;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.Process.Dto
{
    public class CreateProcessDto : IHasCreationTime
    {
        [Required]
        public int ReqId { get; set; }

        [Required]
        public int ReqTypeId { get; set; }

        public int? LocationId { get; set; }
        public int? ExecEmployeeId { get; set; }
        public int? ExecUnitId { get; set; }
        public int? StatusId { get; set; }
        public DateTime? ExecTime { get; set; }
        public DateTime? RequiredCompletionTime { get; set; }

        [JsonIgnore]
        public string State { get; set; }

        [JsonIgnore]
        public bool IsDistribute { get; set; } = false;

        [JsonIgnore]
        public bool IsExpired { get; set; } = false;

        [JsonIgnore]
        public bool IsCompleted { get; set; } = false;

        [Required, ValidRecordStatus]
        public string RecordStatus { get; set; }

        public string MakerId { get; set; }
        public DateTime CreationTime { get; set; } = DateTime.Now;
    }
}
