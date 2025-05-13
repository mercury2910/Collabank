using Collateral.gAMSPro.ModelHelpers;
using System;

namespace Collateral.gAMSPro.TimeOffs.Dto
{
    /// <summary>
    /// <see cref="Collateral.gAMSPro.Models.TSDB_TIME_OFF"/>
    /// </summary>

    public class TimeOffEntity : IAuditDto
    {
        public int Id { get; set; }
        public string TimeOffCode { get; set; }
        public string Reason { get; set; }
        public string Proofs { get; set; }
        public string EmployeeCode { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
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
