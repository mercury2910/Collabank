using Collateral.gAMSPro.ModelHelpers;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Collateral.gAMSPro.ProcessHistory.Dto
{
    /// <summary>
    /// <see cref="Collateral.gAMSPro.Models.TSDB_PROCESS_HISTORY"/>
    /// </summary>
    public class ProcessHistoryEntity
    {
        public int Id { get; set; }
        public int ReqTypeId { get; set; }
        public int ProcessId { get; set; }
        public int LocationId { get; set; }
        public int ExecEmployeeId { get; set; }
        public int UpdaterId { get; set; }
        public int StepId { get; set; }
        public int PreStatusId { get; set; }
        public int PostStatusId { get; set; }
        public int ActionId { get; set; }
        public DateTime ExecTime { get; set; }
        public DateTime RequiredCompletionTime { get; set; }
        public string Position { get; set; }
        public int? ReasonId { get; set; }
        public string ReasonContent { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime? LastModificationTime { get; set; }
    }
}
