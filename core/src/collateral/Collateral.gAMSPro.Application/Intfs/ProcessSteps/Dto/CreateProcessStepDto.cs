using Abp.Domain.Entities.Auditing;
using Collateral.gAMSPro.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.ProcessSteps.Dto
{
    public class CreateProcessStepDto : IHasCreationTime
    {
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

        public List<ActionAndStatusDto> ActionAndStatus { get; set; }
    }

    public class ActionAndStatusDto : IHasCreationTime
    {
        [Required]
        public int StatusId { get; set; }

        [Required]
        public int ActionId { get; set; }

        [Required]
        public int PostStatusId { get; set; }

        [Required, ValidPostProcess]
        public string PostProcess { get; set; }

        public DateTime CreationTime { get; set; } = DateTime.Now;
    }
}
