using System.ComponentModel.DataAnnotations.Schema;
using System;
using Abp.Domain.Entities;
using Collateral.gAMSPro.ModelHelpers;

namespace Collateral.gAMSPro.Models
{
    [Table("TSDB_CLUSTER")]
    public class TSDB_CLUSTER : Entity<int>, IAuditDto
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("CLUSTER_ID")]
        public override int Id { get => base.Id; set => base.Id = value; }

        [Column("CLUSTER_CODE")]
        public string ClusterCode { get; set; }

        [Column("CLUSTER_NAME")]
        public string ClusterName { get; set; }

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
