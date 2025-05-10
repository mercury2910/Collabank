using System;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;

namespace Collateral.gAMSPro.Models
{
    [Table("TSDB_EMPLOYEE_CLUSTER")]
    public class TSDB_EMPLOYEE_CLUSTER : Entity<int>, IHasCreationTime, IHasModificationTime
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EMP_CLUSTER_ID")]
        public override int Id { get => base.Id; set => base.Id = value; }

        [Column("EMPLOYEE_ID")]
        public int EmployeeId { get; set; }

        [Column("CLUSTER_ID")]
        public int ClusterId { get; set; }

        [Column("RECORD_STATUS")]
        public string RecordStatus { get; set; }

        [Column("CREATE_DT")]
        public DateTime CreationTime { get; set; }

        [Column("UPDATE_DT")]
        public DateTime? LastModificationTime { get; set; }
    }
}
