using Abp.Domain.Entities.Auditing;
using Collateral.gAMSPro.Utils;
using System;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.ProcessSteps.Dto
{
    public class UpdateProcessStepDto : IHasCreationTime, IHasModificationTime
    {
        [Required]
        public int Id { get; set; }

        [Required, ValidString]
        public string StepCode { get; set; }

        [Required, ValidString]
        public string StepName { get; set; }

        [Required]
        public int InitialStatusId { get; set; }

        [Required]
        public bool RequiredImage { get; set; }

        [Required]
        public bool RequiredPosition { get; set; }

        [Range(0, int.MaxValue)]
        public int? AllowableRadius { get; set; }

        [Required]
        public bool RequiredCommit { get; set; }
        public string Notes { get; set; }

        [Required, ValidRecordStatus]
        public string RecordStatus { get; set; }

        public string MakerId { get; set; }
        public DateTime CreationTime { get; set; } = DateTime.Now;
        public DateTime? LastModificationTime { get; set; } = DateTime.Now;

    }
}
