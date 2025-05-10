using Abp.Domain.Entities;
using Collateral.gAMSPro.ModelHelpers;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Collateral.gAMSPro.Models
{
    [Table("TSDB_PROCESS_STEP")]
    public class TSDB_PROCESS_STEP: Entity<int>, IAuditDto
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("PROCESS_STEP_ID")]
        public override int Id { get => base.Id; set => base.Id = value; }

        [Column("STEP_CODE")]
        public string StepCode { get; set; }

        [Column("STEP_NAME")]
        public string StepName { get; set; }

        [Column("INITIAL_STATUS_ID")]
        public int InitialStatusId { get; set; }

        [Column("REQUIRED_IMAGE")]
        public bool RequiredImage { get; set; }

        [Column("REQUIRED_POSITION")]
        public bool RequiredPosition { get; set; }

        [Column("ALLOWABLE_RADIUS")]
        public int? AllowableRadius { get; set; }

        [Column("REQUIRED_COMMIT")]
        public bool RequiredCommit { get; set; }

        [Column("NOTES")]
        public string Notes { get; set; }

        [Column("RECORD_STATUS")]
        public string RecordStatus { get; set; }

        [Column("MAKER_ID")]
        public string MakerId { get; set; }

        [Column("AUTH_STATUS")]
        public string AuthStatus { get; set; }

        [Column("CHECKER_ID")]
        public string CheckerId { get; set; }

        [Column("APPROVE_DT")]
        public DateTime? ApprovalTime { get; set; }

        [Column("CREATE_DT")]
        public DateTime CreationTime { get; set; }

        [Column("UPDATE_DT")]
        public DateTime? LastModificationTime { get; set; }
    }
}
