using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Utils;
using System;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.Process.Dto
{
    public class ProcessListFilterDto : IPagedAndSortedResultRequest
    {
        [Required]
        public int ReqId { get; set; }

        public string ReqTypeName { get; set; }
        public string ExecUnitName { get; set; }
        public string ExecEmployeeName { get; set; }
        public string LocationName { get; set; }
        public string Address { get; set; }
        public string ProgressName { get; set; }
        public DateTime? ExecTimeMin { get; set; }
        public DateTime? ExecTimeMax { get; set; }
        public DateTime? RequiredCompletionTimeMin { get; set; }
        public DateTime? RequiredCompletionTimeMax { get; set; }

        public string State { get; set; }
        public int SkipCount { get; set; }

        [Required, Range(1, int.MaxValue)]
        public int MaxResultCount { get; set; }

        public string Sorting { get; set; }
    }
}
