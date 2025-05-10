using System.ComponentModel.DataAnnotations.Schema;
using System;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;

namespace Collateral.gAMSPro.Models
{
    [Table("TSDB_PROCESS_STEP_ACTION")]
    public class TSDB_PROCESS_STEP_ACTION : Entity<int>, IHasCreationTime, IHasModificationTime
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("PRO_ACTION_ID")]
        public override int Id { get => base.Id; set => base.Id = value; }

        [Column("STEP_ID")]
        public int StepId { get; set; }

        [Column("STATUS_ID")]
        public int StatusId { get; set; }

        [Column("ACTION_ID")]
        public int ActionId { get; set; }

        [Column("POSTSTATUS_ID")]
        public int PostStatusId { get; set; }

        [Column("POSTPROCESS")]
        public string PostProcess { get; set; }

        [Column("CREATE_DT")]
        public DateTime CreationTime { get; set; }

        [Column("UPDATE_DT")]
        public DateTime? LastModificationTime { get; set; }
    }
}
