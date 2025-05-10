using GSOFTcore.gAMSPro.Dto;
using GSOFTcore.gAMSPro.ModelHelpers;
using System;

namespace Common.gAMSPro.Intfs.SecurInfo.Dto
{
    public class CM_SECUR_INFO_ENTITY : PagedAndSortedInputDto, IAuditDto
    {
        public string SECUR_INFO_ID { set; get; }
        public string SECUR_INFO_CODE { set; get; }
        public string SECUR_INFO_NAME { set; get; }
        public string SECUR_INFO_NOTES { set; get; }

        // Status
        public string RECORD_STATUS { get; set; }
        public string MAKER_ID { get; set; }
        public DateTime? CREATE_DT { get; set; }
        public string AUTH_STATUS { get; set; }
        public string CHECKER_ID { get; set; }
        public DateTime? APPROVE_DT { get; set; }
        public bool? isChecked { set; get; }
        public string AUTH_STATUS_NAME { set; get; }
        public string RECORD_STATUS_NAME { set; get; }

        // Paging
        public int? TOP { set; get; }
        public int? TotalCount { set; get; }
    }
}
