using Core.gAMSPro.CoreModule.Utils;
using GSOFTcore.gAMSPro.Dto;
using GSOFTcore.gAMSPro.ModelHelpers;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Common.gAMSPro.Intfs.ReportTemplate.Dto
{
    public class CM_REPORT_TEMPLATE_DETAIL_ENTITY : EdiableTableRowDto, IAuditDto
    {
        /// <summary>
        /// <see cref="Common.gAMSPro.Models.CM_REPORT_TEMPLATE"/>
        /// </summary>
        public string REPORT_TEMPLATE_DETAIL_ID { get; set; }


        public string REPORT_TEMPLATE_DETAIL_CONTENT { get; set; }
        [XmlIgnore]
        public string REPORT_TEMPLATE_ID { get; set; }
        public string REPORT_TEMPLATE_DETAIL_CODE { get; set; }
        public string PAGE_SIZE { get; set; }
        public string NOTES { get; set; }
        public bool IsDefault { get; set; }

        [XmlIgnore]
        public string MAKER_ID { get; set; }
        [XmlIgnore]
        public DateTime? CREATE_DT { get; set; }
        [XmlIgnore]
        public string AUTH_STATUS { get; set; }
        [XmlIgnore]
        public string CHECKER_ID { get; set; }
        [XmlIgnore]
        public DateTime? APPROVE_DT { get; set; }
        [XmlIgnore]
        public string RECORD_STATUS { get; set; }
    }
}
