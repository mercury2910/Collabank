using GSOFTcore.gAMSPro.Dto;
using GSOFTcore.gAMSPro.ModelHelpers;
using System;

namespace Common.gAMSPro.Departments.Dto
{
    /// <summary>
    /// <see cref="Common.gAMSPro.Models.CM_DEPARTMENT"/>
    /// </summary>
    public class CM_DEPARTMENT_ENTITY : PagedAndSortedInputDto, IAuditDto
    {
        public string DEP_ID { get; set; }
        public string DEP_CODE { get; set; }
        public string DEP_NAME { get; set; }
        public string DAO_CODE { get; set; }
        public string DAO_NAME { get; set; }
        public string BRANCH_ID { get; set; }
        public string BRANCH_NAME { get; set; }
        public string BRANCH_CODE { get; set; }
        public string GROUP_ID { get; set; }
        public string GROUP_NAME { get; set; }
        public string PARENT_CODE { get; set; }
        public string PARENT_NAME { get; set; }
        public string TEL { get; set; }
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
        public string KHOI_ID { get; set; }
        public string TLNAME { get; set; }
    }
}
