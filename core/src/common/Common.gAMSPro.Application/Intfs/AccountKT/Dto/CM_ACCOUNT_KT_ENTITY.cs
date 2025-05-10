using GSOFTcore.gAMSPro.Dto;
using GSOFTcore.gAMSPro.ModelHelpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Common.gAMSPro.Intfs.AccountKT.Dto
{
    public class CM_ACCOUNT_KT_ENTITY : PagedAndSortedInputDto, IAuditDto
    {
        public string ACCOUNT_KT_ID { set; get; }
        public string ACCOUNT_KT_CODE { set; get; }
        public string ACCOUNT_KT_ACCOUNT { set; get; }
        public string ACCOUNT_KT_NAME { set; get; }
        public string ACCOUNT_KT_TYPE { get; set; }
        public string ACCOUNT_KT_TYPE_NAME { get; set; }
        public string NOTES { get; set; }

        // Status
        public string RECORD_STATUS { get; set; }
        public string MAKER_ID { get; set; }
        public DateTime? CREATE_DT { get; set; }
        public string AUTH_STATUS { get; set; }
        public string CHECKER_ID { get; set; }
        public DateTime? APPROVE_DT { get; set; }
        public bool? isChecked { set; get; }
        public string RECORD_STATUS_NAME { set; get; }
        public string AUTH_STATUS_NAME { set; get; }

        // Paging
        public int? TOP { set; get; }
        public int? TotalCount { set; get; }
    }
}
