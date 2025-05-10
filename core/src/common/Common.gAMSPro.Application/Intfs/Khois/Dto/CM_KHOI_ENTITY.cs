using GSOFTcore.gAMSPro.Dto;
using GSOFTcore.gAMSPro.ModelHelpers;
using System;
using System.Collections.Generic;

namespace Common.gAMSPro.Khois.Dto
{
    /// <summary>
    /// <see cref="Common.gAMSPro.Models.CM_DEPARTMENT"/>
    /// </summary>
    public class CM_KHOI_ENTITY : PagedAndSortedInputDto, IAuditDto
    {

        public string KHOI_ID { get; set; }
        public string KHOI_CODE { get; set; }
        public string KHOI_NAME { get; set; }
        public string NOTES { get; set; }
        public string RECORD_STATUS { get; set; }
        public string MAKER_ID { get; set; }
        public DateTime? CREATE_DT { get; set; }
        public string AUTH_STATUS { get; set; }
        public string CHECKER_ID { get; set; }
        public DateTime? APPROVE_DT { get; set; }
        public string RECORD_STATUS_NAME { get; set; }
        public string AUTH_STATUS_NAME { get; set; }
        public int? TotalCount { get; set; }

        public List<CM_KHOI_DT_ENTITY> CM_KHOI_DTs { get; set; }
        public string CM_KHOI_XML { get; set; }
    }
}
