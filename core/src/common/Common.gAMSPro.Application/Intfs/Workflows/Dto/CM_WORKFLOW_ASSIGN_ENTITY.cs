using Core.gAMSPro.CoreModule.Utils;
using GSOFTcore.gAMSPro.ModelHelpers;
using System;
using System.Xml.Serialization;

namespace Common.gAMSPro.Intfs.Workflows.Dto
{
    /// <summary>
    /// <see cref="Common.gAMSPro.Models.CM_WORKFLOW_ASSIGN"/>
    /// </summary>
    public class CM_WORKFLOW_ASSIGN_ENTITY : EdiableTableRowDto, IAuditDto
    {
        public string WF_ASSIGN_ID { get; set; }
        [XmlIgnore]
        public string WORKFLOW_ID { get; set; }
        public int? WORKFLOW_STEP { get; set; }
        public string ASSIGNS { get; set; }
        public decimal? LIMIT_VALUE_FROM { get; set; }
        public decimal? LIMIT_VALUE_TO { get; set; }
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
