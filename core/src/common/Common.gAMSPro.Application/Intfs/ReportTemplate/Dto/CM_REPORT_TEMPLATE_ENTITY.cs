using GSOFTcore.gAMSPro.Dto;
using GSOFTcore.gAMSPro.ModelHelpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Common.gAMSPro.Intfs.ReportTemplate.Dto
{
    /// <summary>
    /// <see cref="Common.gAMSPro.Models.CM_REPORT_TEMPLATE"/>
    /// </summary>
    public class CM_REPORT_TEMPLATE_ENTITY : PagedAndSortedInputDto, IAuditDto
    {
        public string REPORT_TEMPLATE_ID { get; set; }

        public string REPORT_TEMPLATE_NAME { get; set; }
        public string REPORT_TEMPLATE_STORE { get; set; }
        public string REPORT_TEMPLATE_CODE { get; set; }

        public string NOTES { get; set; }
        public string MAKER_ID { get; set; }
        public DateTime? CREATE_DT { get; set; }
        public string AUTH_STATUS { get; set; }
        public string CHECKER_ID { get; set; }
        public DateTime? APPROVE_DT { get; set; }
        public string RECORD_STATUS { get; set; }

        public List<CM_REPORT_TEMPLATE_DETAIL_ENTITY> REPORT_TEMPLATE_DETAILs { get; set; }
        public string REPORT_TEMPLATE_DETAIL_XML { get; set; }
        public int? TotalCount { get; set; }

    }
}
