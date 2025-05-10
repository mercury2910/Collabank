using Abp.Domain.Entities.Auditing;
using Collateral.gAMSPro.Utils;
using System;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.Clusters.Dto
{
    public class UpdateClusterDto : IHasCreationTime, IHasModificationTime
    {
        public int Id { get; set; }

        [Required, ValidString]
        public string ClusterCode { get; set; }

        [Required, ValidString]
        public string ClusterName { get; set; }

        public string Notes { get; set; }

        [Required, ValidRecordStatus]
        public string RecordStatus { get; set; }

        public string MakerId { get; set; }
        public DateTime CreationTime { get; set; } = DateTime.Now;
        public DateTime? LastModificationTime { get; set; } = DateTime.Now;

    }
}
