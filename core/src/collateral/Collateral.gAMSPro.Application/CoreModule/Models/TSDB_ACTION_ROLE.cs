using System.ComponentModel.DataAnnotations.Schema;
using System;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;

namespace Collateral.gAMSPro.Models
{
    [Table("TSDB_ACTION_ROLE")]
    public class TSDB_ACTION_ROLE : Entity<int>, IHasCreationTime, IHasModificationTime
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ACTION_ROLE_ID")]
        public override int Id { get => base.Id; set => base.Id = value; }

        [Column("ACTION_ID")]
        public int ActionId { get; set; }

        [Column("ROLE_ID")]
        public int RoleId { get; set; }

        [Column("DESCRIPTION")]
        public string Description { get; set; }

        [Column("CREATE_DT")]
        public DateTime CreationTime { get; set; }

        [Column("UPDATE_DT")]
        public DateTime? LastModificationTime { get; set; }
    }
}
