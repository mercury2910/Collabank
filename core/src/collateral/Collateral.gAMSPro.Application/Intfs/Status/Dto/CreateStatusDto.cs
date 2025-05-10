using Abp.Domain.Entities.Auditing;
using Collateral.gAMSPro.Utils;
using System;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.Status.Dto
{
    public class CreateStatusDto : IHasCreationTime
    {
        [Required, ValidString]
        public string StatusCode { get; set; }

        [Required, ValidString]
        public string StatusName { get; set; }

        [Required, ValidString]
        public string StatusRack { get; set; }

        public string Notes { get; set; }

        [Required, ValidRecordStatus]
        public string RecordStatus { get; set; }

        public string MakerId { get; set; }
        public DateTime CreationTime { get; set; } = DateTime.Now;
    }
}
