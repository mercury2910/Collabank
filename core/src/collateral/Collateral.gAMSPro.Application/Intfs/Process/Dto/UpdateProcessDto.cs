using Abp.Domain.Entities.Auditing;
using Collateral.gAMSPro.Utils;
using System;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.Process.Dto
{
    public class UpdateProcessDto : IHasCreationTime
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public int ReqTypeId { get; set; }

        public int? LocationId { get; set; }
        public int? ExecEmployeeId { get; set; }
        public int? ExecUnitId { get; set; }
        public int? ProgressId { get; set; }
        public int? StatusId { get; set; }
        public DateTime? ExecTime { get; set; }
        public DateTime? RequiredCompletionTime { get; set; }

        [Required, ValidRecordStatus]
        public string RecordStatus { get; set; }

        public DateTime CreationTime { get; set; } = DateTime.Now;
        public DateTime? LastModificationTime { get; set; } = DateTime.Now;
    }
}
