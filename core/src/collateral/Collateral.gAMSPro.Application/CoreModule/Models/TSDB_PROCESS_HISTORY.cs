using System.ComponentModel.DataAnnotations.Schema;
using System;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;

namespace Collateral.gAMSPro.Models
{
    [Table("TSDB_PROCESS_HISTORY")]
    public class TSDB_PROCESS_HISTORY : Entity<int>, IHasCreationTime, IHasModificationTime
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("PROCESS_HISTORY_ID")]
        public override int Id { get => base.Id; set => base.Id = value; }

        [Column("REQ_TYPE_ID")]
        public int ReqTypeId { get; set; }

        [Column("PROCESS_ID")]
        public int ProcessId { get; set; }

        [Column("LOCATION_ID")]
        public int LocationId { get; set; }

        [Column("EXEC_EMPLOYEE_ID")]
        public int ExecEmployeeId { get; set; }

        [Column("REQ_UNIT_ID")]
        public int ReqUnitId { get; set; }

        [Column("EXEC_UNIT_ID")]
        public int? ExecUnitId { get; set; }

        [Column("UPDATER")]
        public string Updater { get; set; }

        [Column("STEP_ID")]
        public int StepId { get; set; }

        [Column("PRESTATUS_ID")]
        public int PreStatusId { get; set; }

        [Column("POSTSTATUS_ID")]
        public int PostStatusId { get; set; }

        [Column("ACTION_ID")]
        public int ActionId { get; set; }

        [Column("EXEC_TIME")]
        public DateTime ExecTime { get; set; }

        [Column("REQUIRED_COMPLETION_TIME")]
        public DateTime RequiredCompletionTime { get; set; }

        [Column("POSITION")]
        public string Position { get; set; }

        [Column("REASON_ID")]
        public int? ReasonId { get; set; }

        [Column("REASON_CONTENT")]
        public string ReasonContent { get; set; }

        [Column("CREATE_DT")]
        public DateTime CreationTime { get; set; }

        [Column("UPDATE_DT")]
        public DateTime? LastModificationTime { get; set; }
    }
}
