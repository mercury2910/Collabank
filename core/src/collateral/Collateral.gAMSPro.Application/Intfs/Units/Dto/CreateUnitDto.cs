using Abp.Domain.Entities.Auditing;
using Collateral.gAMSPro.Utils;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Collateral.gAMSPro.Units.Dto
{
    public class CreateUnitDto : IHasCreationTime
    {
        [Required, ValidString]
        public string UnitCode { get; set; }

        [Required, ValidString]
        public string UnitName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string Coordinates { get; set; }
        public string Notes { get; set; }

        [Required, ValidRecordStatus]
        public string RecordStatus { get; set; }

        public string MakerId { get; set; }
        public DateTime CreationTime { get; set; } = DateTime.Now;
    }
}
