using Collateral.gAMSPro.ModelHelpers;
using Newtonsoft.Json;
using System;

namespace Collateral.gAMSPro.ProcessSteps.Dto
{
    /// <summary>
    /// <see cref="Collateral.gAMSPro.Models.TSDB_PROCESS_STEP"/>
    /// </summary>
    public class ProcessStepEntity
    {
        public int Id { get; set; }
        public string StepCode { get; set; }
        public string StepName { get; set; }
        public int InitialStatusId { get; set; }
        public bool RequiredImage { get; set; }
        public bool RequiredPosition { get; set; }
        public int? AllowableRadius { get; set; }
        public bool RequiredCommit { get; set; }
        public string Notes { get; set; }
        public string RecordStatus { get; set; }
        public string MakerId { get; set; }
        public string AuthStatus { get; set; }
        public string CheckerId { get; set; }
        public DateTime? ApprovalTime { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime? LastModificationTime { get; set; }

        [JsonIgnore]
        public int TotalCount { get; set; }
    }
}
