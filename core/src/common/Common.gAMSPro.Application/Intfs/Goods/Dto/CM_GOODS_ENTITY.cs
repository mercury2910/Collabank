using GSOFTcore.gAMSPro.Dto;
using GSOFTcore.gAMSPro.ModelHelpers;
using System;

namespace Common.gAMSPro.Goodss.Dto
{
    /// <summary>
    /// <see cref="Common.gAMSPro.Models.CM_GOODS"/>
    /// </summary>
    public class CM_GOODS_ENTITY : PagedAndSortedInputDto, IAuditDto
    {
        public string GD_ID { get; set; }
        public string GD_CODE { get; set; }
        public string GD_NAME { get; set; }
        public string GD_TYPE_ID { get; set; }
        public string USE_BRANCH { get; set; }
        public decimal? AMORT_RATE { get; set; }
        public string DESCRIPTION { get; set; }
        public string SUP_ID { get; set; }
        public decimal? PRICE { get; set; }
        public string UNIT_ID { get; set; }
        public string NOTES { get; set; }
        public string RECORD_STATUS { get; set; }
        public string MAKER_ID { get; set; }
        public DateTime? CREATE_DT { get; set; }
        public string AUTH_STATUS { get; set; }
        public string CHECKER_ID { get; set; }
        public DateTime? APPROVE_DT { get; set; }
        public string UNIT_CODE { get; set; }
        public string UNIT_NAME { get; set; }
        public string GD_TYPE_NAME { get; set; }
        public string GD_TYPE_CODE { get; set; }
        public string SUP_CODE { get; set; }
        public string SUP_NAME { get; set; }
        public string CD_ID { get; set; }
        public string RECORD_STATUS_NAME { get; set; }
        public string AUTH_STATUS_NAME { get; set; }
        public bool? IsChecked { get; set; }
        public int? TotalCount { get; set; }
    }
}
