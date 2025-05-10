using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Abp.Domain.Entities.Auditing;
using Collateral.gAMSPro.Utils;
using Newtonsoft.Json;

namespace Collateral.gAMSPro.Requests.Dto
{
    public class CreateRequestDto : IHasCreationTime
    {
        [Required, ValidString]
        public string ReqCode { get; set; }

        [Required]
        public int ReqUnitId { get; set; }

        public int? RecordManagerId { get; set; }

        [Required]
        public int ExecUnitId { get; set; }

        [Required]
        public DateTime ReceivingTime { get; set; }

        public string Collateral { get; set; }

        [Required, ValidExecArea]
        public string ExecArea { get; set; }

        [Required, ValidString]
        public string Customer { get; set; }

        public string PhoneNumber { get; set; }

        public string AttachedFileId { get; set; }

        [JsonIgnore]
        public string State { get; set; }

        [JsonIgnore]
        public bool IsDistribute { get; set; } = false;

        [JsonIgnore]
        public bool IsExpired { get; set; } = false;

        [JsonIgnore]
        public bool IsCompleted { get; set; } = false;

        public string Notes { get; set; }

        [Required, ValidRecordStatus]
        public string RecordStatus { get; set; }

        public string MakerId { get; set; }
        public DateTime CreationTime { get; set; } = DateTime.Now;
        public List<ProcessDto> Processes { get; set; }
    }

    public class ProcessDto : IHasCreationTime
    {
        [Required]
        public int ReqTypeId { get; set; }

        public int? LocationId { get; set; }
        public int? ExecEmployeeId { get; set; }
        public int? ExecUnitId { get; set; }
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

        public DateTime CreationTime { get; set; } = DateTime.Now;
    }
}
