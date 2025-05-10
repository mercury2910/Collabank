using GSOFTcore.gAMSPro.Dto;
using GSOFTcore.gAMSPro.ModelHelpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Common.gAMSPro.Intfs.Terms.Dto
{
    public class CM_TERM_ENTITY : PagedAndSortedInputDto, IAuditDto
    {
        public string TERM_ID { get; set; }
        public string TERM_CODE { get; set; }
        public string TERM_NAME { get; set; }
        public DateTime? TERM_DATE { get; set; }
        public string NOTES { get; set; }
        public string BRANCH_CREATE { get; set; }
        public string RECORD_STATUS { get; set; }
        public string MAKER_ID { get; set; }
        public DateTime? CREATE_DT { get; set; }
        public string AUTH_STATUS { get; set; }
        public string CHECKER_ID { get; set; }
        public DateTime? APPROVE_DT { get; set; }
        
        public string BRANCH_NAME { set; get; }

        public string AUTH_STATUS_NAME { set; get; }
        public string RECORD_STATUS_NAME { set; get; }
        public bool? isChecked { set; get; }

        public int? TotalCount { get; set; }
        public int? TOP { set; get; }
        public string ASSET_FLOG_CODE { get; set; }
        public string ASSET_SERIAL_NO { get; set; }
    }
}
