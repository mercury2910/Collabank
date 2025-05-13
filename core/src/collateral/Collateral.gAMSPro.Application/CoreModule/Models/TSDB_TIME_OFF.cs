using System.ComponentModel.DataAnnotations.Schema;
using System;
using Abp.Domain.Entities;
using Collateral.gAMSPro.ModelHelpers;

namespace Collateral.gAMSPro.Models
{
    [Table("TSDB_TIME_OFF")]
    public class TSDB_TIME_OFF: Entity<int>, IAuditDto
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("TIME_OFF_ID")]
        public override int Id { get => base.Id; set => base.Id = value; }

        [Column("TIME_OFF_CODE")]
        public string TimeOffCode { get; set; }

        [Column("EMPLOYEE_ID")]
        public int EmployeeId { get; set; }

        [Column("REASON")]
        public string Reason { get; set; }

        [Column("PROOFS")]
        public string Proofs { get; set; }

        // [Column("EMPLOYEE_CODE")]
        // public string EmployeeCode { get; set; }

        // [Column("EMPLOYEE_NAME")]
        // public string EmployeeName { get; set; }

        [Column("START_TIME")]
        public DateTime StartTime { get; set; }

        [Column("END_TIME")]
        public DateTime EndTime { get; set; }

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
