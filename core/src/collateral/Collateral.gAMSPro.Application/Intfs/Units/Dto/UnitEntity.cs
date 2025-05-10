using Collateral.gAMSPro.ModelHelpers;
using Newtonsoft.Json;
using System;

namespace Collateral.gAMSPro.Units.Dto
{
    /// <summary>
    /// <see cref="Collateral.gAMSPro.Models.TSDB_UNIT"/>
    /// </summary>
    public class UnitEntity: IAuditDto
    {
        public int Id { get; set; }
        public string UnitCode { get; set; }
        public string UnitName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string Coordinates { get; set; }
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
