using GSOFTcore.gAMSPro.Dto;
using GSOFTcore.gAMSPro.ModelHelpers;
using System;

namespace Common.gAMSPro.SupplierTypes.Dto
{
    /// <summary>
    /// <see cref="Common.gAMSPro.Models.CM_SUPPLIERTYPE"/>
    /// </summary>
    public class CM_SUPPLIERTYPE_ENTITY : PagedAndSortedInputDto, IAuditDto
    {
        public string SUP_TYPE_ID { get; set; }
        public string SUP_TYPE_CODE { get; set; }
        public string SUP_TYPE_NAME { get; set; }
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
    }
}
