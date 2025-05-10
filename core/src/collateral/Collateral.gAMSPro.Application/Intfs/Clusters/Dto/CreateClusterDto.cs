using Abp.Domain.Entities.Auditing;
using Collateral.gAMSPro.Utils;
using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace Collateral.gAMSPro.Clusters.Dto
{
    public class CreateClusterDto: IHasCreationTime
    {
        [Required, ValidString]
        public string ClusterCode { get; set; }

        [Required, ValidString]
        public string ClusterName { get; set; }

        public string Notes { get; set; }

        public string MakerId { get; set; }

        [Required, ValidRecordStatus]
        public string RecordStatus { get; set; }

        public DateTime CreationTime { get; set; } = DateTime.Now;
        public List <int> UnitIds { get; set; }
        public List<int> EmployeeIds { get; set; }
    }
}
