using Collateral.gAMSPro.ModelHelpers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Collateral.gAMSPro.RequestTypes.Dto
{
    /// <summary>
    /// <see cref="Collateral.gAMSPro.Models.TSDB_REQUESTTYPE"/>
    /// </summary>

    public class RequestTypeEntity : IAuditDto
    {
        public int Id { get; set; }
        public string ReqTypeCode { get; set; }
        public string ReqTypeName { get; set; }
        public string ResultType { get; set; }
        public List<int> StepOrder { get; set; }
        public int? TotalTimeInProvince { get; set; }
        public int? TotalTimeOutProvince { get; set; }
        public bool RequiredCommitInProvince { get; set; }
        public bool RequiredCommitOutProvince { get; set; }
        public string Notes { get; set; }
        public string RecordStatus { get; set; }
        public string MakerId { get; set; }
        public string AuthStatus { get; set; }
        public string CheckerId { get; set; }
        public DateTime? ApprovalTime { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime? LastModificationTime { get; set; }

        [JsonIgnore]
        public int TotalCount { get; set; }
    }
}
