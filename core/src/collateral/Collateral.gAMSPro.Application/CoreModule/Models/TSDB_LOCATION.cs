using Abp.Domain.Entities;
using Collateral.gAMSPro.ModelHelpers;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Collateral.gAMSPro.Models
{
    [Table("TSDB_LOCATION")]
    public class TSDB_LOCATION : Entity<int>, IAuditDto
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("LOCATION_ID")]
        public override int Id { get => base.Id; set => base.Id = value; }

        [Column("LOCATION_CODE")]
        public string LocationCode { get; set; }

        [Column("LOCATION_NAME")]
        public string LocationName { get; set; }

        [Column("ADDRESS")]
        public string Address { get; set; }

        [Column("COORDINATES")]
        public string Coordinates { get; set; }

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
