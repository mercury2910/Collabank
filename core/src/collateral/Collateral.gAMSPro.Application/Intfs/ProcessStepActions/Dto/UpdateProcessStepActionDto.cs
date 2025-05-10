using Abp.Domain.Entities.Auditing;
using Collateral.gAMSPro.Utils;
using System;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.ProcessStepActions.Dto
{
    public class UpdateProcessStepActionDto : IHasCreationTime
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public int StepId { get; set; }

        [Required]
        public int StatusId { get; set; }

        [Required]
        public int ActionId { get; set; }

        [Required]
        public int PostStatusId { get; set; }

        [Required, ValidPostProcess]
        public string PostProcess { get; set; }

        public DateTime CreationTime { get; set; } = DateTime.Now;
        public DateTime? LastModificationTime { get; set; } = DateTime.Now;
    }
}
