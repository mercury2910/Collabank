using Abp.Domain.Entities;
using Collateral.gAMSPro.ModelHelpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Collateral.gAMSPro.Models
{
    [Table("TSDB_REQUEST")]
    public class TSDB_REQUEST : Entity<int>, IAuditDto
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("REQ_ID")]
        public override int Id { get => base.Id; set => base.Id = value; }

        [Column("REQ_CODE")]
        public string ReqCode { get; set; }

        [Column("REQ_UNIT_ID")]
        public int ReqUnitId { get; set; }

        [Column("RECORD_MANAGER_ID")]
        public int RecordManagerId { get; set; }

        [Column("EXEC_UNIT_ID")]
        public int ExecUnitId { get; set; }

        [Column("RECEIVING_TIME")]
        public DateTime ReceivingTime { get; set; }

        [Column("PROGRESS_ID")]
        public int? ProgressId { get; set; }

        [Column("COLLATERAL")]
        public string Collateral { get; set; }

        [Column("EXEC_AREA")]
        public string ExecArea { get; set; }

        [Column("CUSTOMER")]
        public string Customer { get; set; }

        [Column("PHONE_NUMBER")]
        public string PhoneNumber { get; set; }

        [Column("REQ_TYPE_ORDER")]
        public List<int> ReqTypeOrder { get; set; } // This will be stored as JSON

        [Column("ATTATCHED_FILE_ID")]
        public string AttachedFileId { get; set; }

        [Column("IS_DISTRIBUTED")]
        [DefaultValue(false)]
        public bool IsDistributed { get; set; }

        [Column("IS_EXPIRED")]
        [DefaultValue(false)]
        public bool IsExpired { get; set; }

        [Column("IS_COMPLETED")]
        [DefaultValue(false)]
        public bool IsCompleted { get; set; }

        [Column("NOTES")]
        public string Notes { get; set; }

        [Column("STATE")]
        public string State { get; set; }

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
