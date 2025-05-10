using System.ComponentModel.DataAnnotations.Schema;
using System;
using Abp.Domain.Entities;

namespace Collateral.gAMSPro.Models
{
    [Table("TSDB_PROCESS_FILE")]
    public class TSDB_PROCESS_FILE : Entity<int>
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("PROCESS_FILE_ID")]
        public override int Id { get => base.Id; set => base.Id = value; }

        [Column("FILE_ID")]
        public string FileId { get; set; }

        [Column("PROCESS_HISTORY_ID")]
        public int ProcessHistoryId { get; set; }

        [Column("CREATE_DT")]
        public DateTime CreationTime { get; set; }

        [Column("UPDATE_DT")]
        public DateTime? LastModificationTime { get; set; }
    }
}
