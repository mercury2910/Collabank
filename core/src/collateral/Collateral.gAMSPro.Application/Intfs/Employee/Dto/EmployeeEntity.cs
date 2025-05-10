using System;
using Collateral.gAMSPro.ModelHelpers;

namespace Collateral.gAMSPro.Employee.Dto
{
    /// <summary>
    /// <see cref="Collateral.gAMSPro.Models.TSDB_EMPLOYEE"/>
    /// </summary>
    public class EmployeeEntity: IAuditDto
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string PhoneNumber { get; set; }
        public string Title { get; set; }
        public string BranchId { get; set; }
        public string DepId { get; set; }
        public int? UnitId { get; set; }
        public string Notes { get; set; }
        public string RecordStatus { get; set; }
        public string MakerId { get; set; }
        public string AuthStatus { get; set; }
        public string CheckerId { get; set; }
        public DateTime? ApprovalTime { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime? LastModificationTime { get; set; }
    }
}
