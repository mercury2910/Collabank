using GSOFTcore.gAMSPro.Dto;
using GSOFTcore.gAMSPro.ModelHelpers;
using System;

namespace Common.gAMSPro.Branchs.Dto
{
    /// <summary>
    /// <see cref="Common.gAMSPro.Models.CM_BRANCH"/>
    /// </summary>
    public class CM_BRANCH_ENTITY : PagedAndSortedInputDto, IAuditDto
    {
        public string BRANCH_ID { get; set; }
        public string FATHER_ID { get; set; }
        public string IS_POTENTIAL { get; set; }
        public string BRANCH_CODE { get; set; }
        public string BRANCH_NAME { get; set; }
        public string DAO_CODE { get; set; }
        public string DAO_NAME { get; set; }
        public string REGION_ID { get; set; }
        public string BRANCH_TYPE { get; set; }
        public string ADDR { get; set; }
        public string PROVICE { get; set; }
        public string TEL { get; set; }
        public string TAX_NO { get; set; }
        public string NOTES { get; set; }
        public string RECORD_STATUS { get; set; }
        public string MAKER_ID { get; set; }
        public DateTime? CREATE_DT { get; set; }
        public string AUTH_STATUS { get; set; }
        public string CHECKER_ID { get; set; }
        public DateTime? APPROVE_DT { get; set; }
        public string F_BRANCH_CODE { get; set; }
        public string F_BRANCH_NAME { get; set; }
        public string AUTH_STATUS_NAME { get; set; }
        public string RECORD_STATUS_NAME { get; set; }
        public string BRANCH_FILTER { get; set; }
        public string FATHER_CODE { get; set; }
        public string REGION_CODE { get; set; }
        public string REGION_NAME { get; set; }
        public Nullable<int> TOP { get; set; }
        public string BRANCH_LOGIN { get; set; }
        public int? TotalCount { get; set; }
        public bool? INDEPENDENT_UNIT { get; set; }
        public bool? IsChecked { get; set; }
        public bool? IsLoadAll { get; set; }
        public string ACC_CODE { get; set; }
        public string TLNAME { get; set; }

    }
}
