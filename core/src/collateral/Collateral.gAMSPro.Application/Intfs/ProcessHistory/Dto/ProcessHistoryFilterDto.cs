using Abp.Application.Services.Dto;
using System;
using System.ComponentModel.DataAnnotations;


namespace Collateral.gAMSPro.ProcessHistory.Dto
{
    public class ProcessHistoryFilterDto : IPagedAndSortedResultRequest
    {
        [Required]
        public int ReqId { get; set; }

        public int? ProcessId { get; set; }
        public string ReqTypeName { get; set; }
        public string LocationName { get; set; }
        public string ExecEmployeeName { get; set; }
        public string UpdaterName { get; set; }
        public string StepName { get; set; }
        public string PreStatusName { get; set; }
        public string PostStatusName { get; set; }
        public string ActionName { get; set; }
        public DateTime? ExecTime { get; set; }
        public DateTime? RequiredCompletionTime { get; set; }
        public string Position { get; set; }
        public string ReasonName { get; set; }
        public int SkipCount { get; set; }

        [Required, Range(1,int.MaxValue)] 
        public int MaxResultCount { get; set; }

        public string Sorting { get; set; }
    }
}
