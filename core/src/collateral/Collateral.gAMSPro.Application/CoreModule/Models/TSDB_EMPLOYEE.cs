using Abp.Domain.Entities;
using Collateral.gAMSPro.ModelHelpers;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Collateral.gAMSPro.Models
{
    [Table("TSDB_EMPLOYEE")]
    public class TSDB_EMPLOYEE : Entity<int>, IAuditDto
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EMPLOYEE_ID")]
        public override int Id { get => base.Id; set => base.Id = value; }

        [Column("EMPLOYEE_CODE")]
        public string EmployeeCode { get; set; }

        [Column("EMPLOYEE_NAME")]
        public string EmployeeName { get; set; }

        [Column("USERNAME")]
        public string Username { get; set; }

        [Column("PHONE_NUMBER")]
        public string PhoneNumber { get; set; }

        [Column("TITLE")]
        public string Title { get; set; }

        [Column("BRANCH_ID")]
        public string BranchId { get; set; }

        [Column("DEP_ID")]
        public string DepId { get; set; }

        [Column("UNIT_ID")]
        public int? UnitId { get; set; }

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
