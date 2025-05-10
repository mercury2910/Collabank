using System.ComponentModel.DataAnnotations.Schema;
using System;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;

namespace Collateral.gAMSPro.Models
{
    [Table("TSDB_PROCESS_STEP_REQUESTTYPE")]
    public class TSDB_PROCESS_STEP_REQUESTTYPE : Entity<int>, IHasCreationTime, IHasModificationTime
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("PRO_REQTYPE_ID")]
        public override int Id { get => base.Id; set => base.Id = value; }

        [Column("STEP_ID")]
        public int StepId { get; set; }

        [Column("REQ_TYPE_ID")]
        public int ReqTypeId { get; set; }

        [Column("TIME_IN_PROVINCE")]
        public int? TimeInProvince { get; set; }

        [Column("TIME_OUT_PROVINCE")]
        public int? TimeOutProvince { get; set; }

        [Column("CREATE_DT")]
        public DateTime CreationTime { get; set; }

        [Column("UPDATE_DT")]
        public DateTime? LastModificationTime { get; set; }
    }
}
