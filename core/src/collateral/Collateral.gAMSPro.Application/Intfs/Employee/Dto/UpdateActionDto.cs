using Abp.Domain.Entities.Auditing;
using Collateral.gAMSPro.Utils;
using System;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.Employee.Dto
{
    public class UpdateEmployeeDto : IHasCreationTime, IHasModificationTime
    {
        [Required]
        public int Id { get; set; }

        [Required, ValidString]
        public string EmployeeCode { get; set; }

        [Required, ValidString]
        public string EmployeeName { get; set; }

        public string PhoneNumber { get; set; }
        public string Title { get; set; }
        public string BranchId { get; set; }
        public string DepId { get; set; }
        public int? UnitId { get; set; }
        public string Notes { get; set; }

        [Required, ValidRecordStatus]
        public string RecordStatus { get; set; }

        public string MakerId { get; set; }
        public DateTime CreationTime { get; set; } = DateTime.Now;
        public DateTime? LastModificationTime { get; set; } = DateTime.Now;

    }
}
