using Abp.Domain.Entities.Auditing;
using System;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.ProcessStepRequestTypes.Dto
{
    public class CreateProcessStepRequestTypeDto : IHasCreationTime, IProcessStepRequestType
    {
        [Required]
        public int StepId { get; set; }

        [Required]
        public int ReqTypeId { get; set; }

        public int? TimeInProvince { get; set; }
        public int? TimeOutProvince { get; set; }

        public DateTime CreationTime { get; set; } = DateTime.Now;
    }
}
