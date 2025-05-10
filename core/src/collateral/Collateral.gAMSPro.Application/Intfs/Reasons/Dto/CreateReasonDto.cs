using Abp.Domain.Entities.Auditing;
using Collateral.gAMSPro.Utils;
using System;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.Reasons.Dto
{
    public class CreateReasonDto : IHasCreationTime
    {
        [Required, ValidString]
        public string ReasonName { get; set; }

        [Required]
        public int ActionId { get; set; }

        public string Notes { get; set; }

        [Required, ValidRecordStatus]
        public string RecordStatus { get; set; }

        public string MakerId { get; set; }
        public DateTime CreationTime { get; set; } = DateTime.Now;
    }
}
