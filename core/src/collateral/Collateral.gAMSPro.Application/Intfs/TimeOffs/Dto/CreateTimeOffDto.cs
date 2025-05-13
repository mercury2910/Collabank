using Abp.Domain.Entities.Auditing;
using Collateral.gAMSPro.Utils;
using System;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.TimeOffs.Dto
{
    public class CreateTimeOffDto : IHasCreationTime
    {
        [Required, ValidString]
        public string TimeOffCode { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        public string Reason { get; set; }

        public string Proofs { get; set; }

        [Required]
        public DateTime StartTime { get; set; } 
        
        [Required]
        public DateTime EndTime { get; set; }

        public string Notes { get; set; }

        [Required, ValidRecordStatus]
        public string RecordStatus { get; set; }

        public string MakerId { get; set; }
        public DateTime CreationTime { get; set; } = DateTime.Now;
    }
}
