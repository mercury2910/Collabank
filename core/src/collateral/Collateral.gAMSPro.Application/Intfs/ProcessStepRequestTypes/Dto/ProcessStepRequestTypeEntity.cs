using Abp.Domain.Entities.Auditing;
using Collateral.gAMSPro.ModelHelpers;
using System;

namespace Collateral.gAMSPro.ProcessStepRequestTypes.Dto
{
    /// <summary>
    /// <see cref="Collateral.gAMSPro.Models.TSDB_PROCESS_STEP_REQUESTTYPE"/>
    /// </summary>

    public class ProcessStepRequestTypeEntity : IHasCreationTime, IHasModificationTime
    {
        public int Id { get; set; }
        public int StepId { get; set; }
        public int ReqTypeId { get; set; }
        public int? TimeInProvince { get; set; }
        public int? TimeOutProvince { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime? LastModificationTime { get; set; }
    }
}
