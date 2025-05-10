using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.ProcessStepRequestTypes.Dto
{
    public class ProcessStepRequestTypeFilterDto : IPagedAndSortedResultRequest
    {
        [Required]
        public int ReqTypeId { get; set; }

        public string StepName { get; set; }
        public int? TimeInProvince { get; set; }
        public int? TimeOutProvince { get; set; }
        public int SkipCount { get; set; }

        [Required, Range(1,int.MaxValue)] 
        public int MaxResultCount { get; set; }

        public string Sorting { get; set; }
    }
}
