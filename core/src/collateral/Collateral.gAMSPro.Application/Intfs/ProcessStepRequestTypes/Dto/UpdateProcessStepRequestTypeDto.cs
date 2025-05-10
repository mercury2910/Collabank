using Abp.Domain.Entities.Auditing;
using System;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.ProcessStepRequestTypes.Dto
{
    public class UpdateProcessStepRequestTypeDto : IHasCreationTime, IHasModificationTime, IProcessStepRequestType
    {
        [Required]
        public int Id { get; set; }
        public int StepId { get; set; }
        public int ReqTypeId { get; set; }
 
        [Range(0, int.MaxValue)]
        public int? TimeInProvince { get; set; }

        [Range(0, int.MaxValue)]
        public int? TimeOutProvince { get; set; }

        public DateTime CreationTime { get; set; } = DateTime.Now;
        public DateTime? LastModificationTime { get; set; } = DateTime.Now;
    }
}
