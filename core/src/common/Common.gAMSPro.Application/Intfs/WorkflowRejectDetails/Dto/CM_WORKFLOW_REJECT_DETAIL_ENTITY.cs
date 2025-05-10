using System;
namespace Common.gAMSPro.Intfs.WorkflowRejectDetails.Dto
{
    public class CM_WORKFLOW_REJECT_DETAIL_ENTITY
    {
        public string TRANSACTION_ID { get; set; }
        public string CHECKER_ID { get; set; }
        public string BRANCH_NAME { get; set; }
        public string NOTES { get; set; }
        /// <summary>
        /// luctv bo sung 2 bien ngay tu choi & ho ten day du nguoi tu choi.
        /// </summary>
        public DateTime? REJECT_DT { get; set; }
        public string FULLNAME { get; set; }
        public int? TotalCount { get; set; }
    }
}
