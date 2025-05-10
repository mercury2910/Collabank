using System;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;

namespace Collateral.gAMSPro.Models
{
    [Table("TSDB_UNIT_CLUSTER")]
    public class TSDB_UNIT_CLUSTER : Entity<int>, IHasCreationTime, IHasModificationTime
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("UNIT_CLUSTER_ID")]
        public override int Id { get => base.Id; set => base.Id = value; }

        [Column("CLUSTER_ID")]
        public int ClusterId { get; set; }

        [Column("UNIT_ID")]
        public int UnitId { get; set; }

        [Column("CREATE_DT")]
        public DateTime CreationTime { get; set; }

        [Column("UPDATE_DT")]
        public DateTime? LastModificationTime { get; set; }
    }
}
