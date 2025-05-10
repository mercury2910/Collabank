using System.ComponentModel.DataAnnotations.Schema;
using System;
using Abp.Domain.Entities;
using Collateral.gAMSPro.ModelHelpers;

namespace Collateral.gAMSPro.Models
{
    [Table("TSDB_STATUS")]
    public class TSDB_STATUS : Entity<int>, IAuditDto
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("STATUS_ID")]
        public override int Id { get => base.Id; set => base.Id = value; }

        [Column("STATUS_CODE")]
        public string StatusCode { get; set; }

        [Column("STATUS_NAME")]
        public string StatusName { get; set; }

        [Column("STATUS_RACK")]
        public string StatusRack { get; set; }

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
