using GSOFTcore.gAMSPro.Dto;
using GSOFTcore.gAMSPro.ModelHelpers;
using System;
using System.Xml.Serialization;

namespace Common.gAMSPro.Khois.Dto
{
    /// <summary>
    /// <see cref="Common.gAMSPro.Models.CM_KHOI_DT_ENTITY"/>
    /// </summary>
    public class CM_KHOI_DT_ENTITY : PagedAndSortedInputDto, IAuditDto
    {
        public string KDT_ID { get; set; }
        public string KHOI_ID { get; set; }
        public string KHOI_CODE { get; set; }
        public string KHOI_NAME { get; set; }
        public string DEP_ID { get; set; }
        public string BRANCH_ID { get; set; }
        public string NOTES { get; set; }
        public string RECORD_STATUS { get; set; }

        public decimal? TSCD { get; set; }
        public decimal? CCLD { get; set; }
        public decimal? BTSC { get; set; }

        [XmlIgnore]
        public string RECORD_STATUS_NAME { get; set; }
        [XmlIgnore]
        public int? TotalCount { get; set; }
        [XmlIgnore]
        public string BRANCH_CODE { get; set; }
        [XmlIgnore]
        public string BRANCH_NAME { get; set; }
        [XmlIgnore]
        public string DEP_CODE { get; set; }
        [XmlIgnore]
        public string DEP_NAME { get; set; }
        public string MAKER_ID { get; set; }
        public DateTime? CREATE_DT { get; set; }
        public string AUTH_STATUS { get; set; }
        public string CHECKER_ID { get; set; }
        public DateTime? APPROVE_DT { get; set; }
    }
}
