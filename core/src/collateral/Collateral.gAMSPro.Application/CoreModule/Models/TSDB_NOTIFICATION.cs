using System.ComponentModel.DataAnnotations.Schema;
using System;
using Abp.Domain.Entities;
using System.ComponentModel;

namespace Collateral.gAMSPro.Models
{
    [Table("TSDB_NOTIFICATION")]
    public class TSDB_NOTIFICATION : Entity<int>
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("NOTIFICATION_ID")]
        public override int Id { get => base.Id; set => base.Id = value; }

        [Column("ONE_SIGNAL_ID")]
        public string OneSignalId { get; set; }

        [Column("ONE_SIGNAL_NOTIFICATION_ID")]
        public string OneSignalNotificationId { get; set; }

        [Column("HEADING")]
        public string Heading { get; set; }

        [Column("CONTENT")]
        public string Content { get; set; }

        [Column("IS_READ")]
        [DefaultValue(false)]
        public bool IsRead { get; set; }

        [Column("CREATE_DT")]
        public DateTime CreationTime { get; set; }

        [Column("UPDATE_DT")]
        public DateTime? LastModificationTime { get; set; }
    }
}
