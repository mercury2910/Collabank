using Abp.Domain.Entities.Auditing;
using Collateral.gAMSPro.Utils;
using System;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.Locations.Dto
{
    public class CreateLocationDto : IHasCreationTime
    {
        [Required, ValidString]
        public string LocationCode { get; set; }

        [Required, ValidString]
        public string LocationName { get; set; }

        public string Address { get; set; }

        public string Coordinates { get; set; }

        public string Notes { get; set; }

        [Required, ValidRecordStatus]
        public string RecordStatus { get; set; }

        public string MakerId { get; set; }
        public DateTime CreationTime { get; set; } = DateTime.Now;
    }
}
