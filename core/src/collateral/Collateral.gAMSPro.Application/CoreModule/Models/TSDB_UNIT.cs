using Abp.Domain.Entities;
using Collateral.gAMSPro.ModelHelpers;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Collateral.gAMSPro.Models
{
    [Table("TSDB_UNIT")]
    public class TSDB_UNIT : Entity<int>, IAuditDto
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("UNIT_ID")]
        public override int Id { get => base.Id; set => base.Id = value; }

        [Column("UNIT_CODE")]
        public string UnitCode { get; set; }

        [Column("UNIT_NAME")]
        public string UnitName { get; set; }

        [Column("ADDRESS")]
        public string Address { get; set; }

        [Column("COORDINATES")]
        public string Coordinates { get; set; }

        [Column("PHONE_NUMBER")]
        public string PhoneNumber { get; set; }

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
