using Abp.Domain.Entities.Auditing;
using Collateral.gAMSPro.ModelHelpers;
using System;

namespace Collateral.gAMSPro.ProcessStepActions.Dto
{
    /// <summary>
    /// <see cref="Collateral.gAMSPro.Models.TSDB_PROCESS_STEP_ACTION"/>
    /// </summary>
    public class ProcessStepActionEntity: IHasCreationTime, IHasModificationTime
    {
        public int Id { get; set; }
        public int StepId { get; set; }
        public int StatusId { get; set; }
        public int ActionId { get; set; }
        public int PostStatusId { get; set; }
        public string PostProcess { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime? LastModificationTime { get; set; }
    }
}
