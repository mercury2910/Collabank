using Abp.Domain.Entities;
using Collateral.gAMSPro.ModelHelpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Collateral.gAMSPro.Models
{
    [Table("TSDB_REQUESTTYPE")]
    public class TSDB_REQUESTTYPE : Entity<int>, IAuditDto
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("REQ_TYPE_ID")]
        public override int Id { get => base.Id; set => base.Id = value; }

        [Column("REQ_TYPE_CODE")]
        public string ReqTypeCode { get; set; }

        [Column("REQ_TYPE_NAME")]
        public string ReqTypeName { get; set; }

        [Column("RESULT_TYPE")]
        public string ResultType { get; set; }

        [Column("STEP_ORDER")]
        public List<int> StepOrder { get; set; } // This will be stored as JSON

        [Column("TOTAL_TIME_IN_PROVINCE")]
        public int? TotalTimeInProvince { get; set; }

        [Column("TOTAL_TIME_OUT_PROVINCE")]
        public int? TotalTimeOutProvince { get; set; }

        [Column("REQUIRED_COMMIT_IN_PROVINCE")]
        public bool RequiredCommitInProvince { get; set; }

        [Column("REQUIRED_COMMIT_OUT_PROVINCE")]
        public bool RequiredCommitOutProvince { get; set; }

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
