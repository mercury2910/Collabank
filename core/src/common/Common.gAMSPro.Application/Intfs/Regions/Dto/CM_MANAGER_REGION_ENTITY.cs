using GSOFTcore.gAMSPro.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Common.gAMSPro.Intfs.Manager.Dto
{
    public class CM_MANAGER_REGION_ENTITY : PagedAndSortedInputDto
    {
        public string MANAGER_ID { get; set; }
        public string TLNAME { get; set; }
        public string TLFULLNAME { get; set; }
        public string TLSUBBRID { get; set; }
        public string BRANCH_NAME { get; set; }
        public string BRANCH_CODE { get; set; }
        public string REGION_ID { get; set; }
        public string REGION_NAME { get; set; }
        public string REGION_CODE { get; set; }
        public string BRANCH_TYPE { get; set; }
        public string ROLENAME { get; set; }
        public string ROLE_ID { get; set; }
        public int? TotalCount { get; set; }
        public string BRANCH_ID { get; set; }

    }
}
