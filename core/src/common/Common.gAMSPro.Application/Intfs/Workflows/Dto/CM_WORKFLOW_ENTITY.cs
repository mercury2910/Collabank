using Common.gAMSPro.Intfs.Workflows.Dto;
using GSOFTcore.gAMSPro.Dto;
using GSOFTcore.gAMSPro.ModelHelpers;
using System;
using System.Collections.Generic;

namespace Common.gAMSPro.Workflows.Dto
{
    /// <summary>
    /// <see cref="Common.gAMSPro.Models.CM_WORKFLOW"/>
    /// </summary>
    public class CM_WORKFLOW_ENTITY : PagedAndSortedInputDto, IAuditDto
    {
        public string WORKFLOW_ID { get; set; }
        public string FUNCTION_ID { get; set; }
        public string MENU_NAME { get; set; }
        public string APPROVE_LEVEL { get; set; }
        public int? STEP_NUMBERS { get; set; }
        public string NEXT_LEVEL { get; set; }
        public decimal? LIMIT_VALUE_FROM { get; set; }
        public decimal? LIMIT_VALUE_FROM_FROM { get; set; }
        public decimal? LIMIT_VALUE_FROM_TO { get; set; }
        public decimal? LIMIT_VALUE_TO { get; set; }
        public decimal? LIMIT_VALUE_TO_FROM { get; set; }
        public decimal? LIMIT_VALUE_TO_TO { get; set; }
        public string RECORD_STATUS { get; set; }
        public string MAKER_ID { get; set; }
        public DateTime? CREATE_DT { get; set; }
        public string AUTH_STATUS { get; set; }
        public string CHECKER_ID { get; set; }
        public DateTime? APPROVE_DT { get; set; }
        public string RECORD_STATUS_NAME { get; set; }
        public string AUTH_STATUS_NAME { get; set; }

        public List<CM_WORKFLOW_ASSIGN_ENTITY> WORKFLOW_ASSIGNs { get; set; }
        public string WORKFLOW_ASSIGN_XML { get; set; }
        public int? TotalCount { get; set; }
    }
}
