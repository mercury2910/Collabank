using GSOFTcore.gAMSPro.Dto;
using GSOFTcore.gAMSPro.ModelHelpers;
using System;

namespace Common.gAMSPro.InsuCompanies.Dto
{
    /// <summary>
    /// <see cref="Common.gAMSPro.Models.CM_INSU_COMPANY"/>
    /// </summary>
    public class CM_INSU_COMPANY_ENTITY : PagedAndSortedInputDto, IAuditDto
    {
        public string INSU_COMPANY_ID { get; set; }
        public string INSU_COMPANY_CODE { get; set; }
        public string NAME { get; set; }
        public string ADDR { get; set; }
        public string EMAIL { get; set; }
        public string TEL { get; set; }
        public string TAX_NO { get; set; }
        public string CONTACT_PERSON { get; set; }
        public string NOTES { get; set; }
        public string RECORD_STATUS { get; set; }
        public string MAKER_ID { get; set; }
        public DateTime? CREATE_DT { get; set; }
        public string AUTH_STATUS { get; set; }
        public string CHECKER_ID { get; set; }
        public DateTime? APPROVE_DT { get; set; }
        public string AUTH_STATUS_NAME { get; set; }
        public string RECORD_STATUS_NAME { get; set; }
        public int? TotalCount { get; set; }
    }
}
