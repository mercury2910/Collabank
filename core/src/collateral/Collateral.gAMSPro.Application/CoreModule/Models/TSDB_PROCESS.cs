using System.ComponentModel.DataAnnotations.Schema;
using System;
using Abp.Domain.Entities;
using System.ComponentModel;

namespace Collateral.gAMSPro.Models
{
    [Table("TSDB_PROCESS")]
    public class TSDB_PROCESS : Entity<int>
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("PROCESS_ID")]
        public override int Id { get => base.Id; set => base.Id = value; }

        [Column("REQ_ID")]
        public int ReqId { get; set; }

        [Column("REQ_TYPE_ID")]
        public int ReqTypeId { get; set; }

        [Column("LOCATION_ID")]
        public int? LocationId { get; set; }

        [Column("EXEC_EMPLOYEE_ID")]
        public int? ExecEmployeeId { get; set; }

        [Column("EXEC_UNIT_ID")]
        public int? ExecUnitId { get; set; }

        [Column("PROGRESS_ID")]
        public int? ProgressId { get; set; }

        [Column("STATUS_ID")]
        public int? StatusId { get; set; }

        [Column("EXEC_TIME")]
        public DateTime? ExecTime { get; set; }

        [Column("REQUIRE_COMPLETION_TIME")]
        public DateTime? RequiredCompletionTime { get; set; }

        [Column("STATE")]
        public string State { get; set; }

        [Column("IS_DISTRIBUTED")]
        [DefaultValue(false)]
        public bool IsDistributed { get; set; }

        [Column("IS_EXPIRED")]
        [DefaultValue(false)]
        public bool IsExpired { get; set; }

        [Column("IS_COMPLETED")]
        [DefaultValue(false)]
        public bool IsCompleted { get; set; }

        [Column("RECORD_STATUS")]
        public string RecordStatus { get; set; }

        [Column("CREATE_DT")]
        public DateTime CreationTime { get; set; }

        [Column("UPDATE_DT")]
        public DateTime? LastModificationTime { get; set; }
    }
}
