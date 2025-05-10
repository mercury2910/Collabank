using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;


namespace Collateral.gAMSPro.ProcessStepActions.Dto
{
    public class ProcessStepActionFilterDto : IPagedAndSortedResultRequest
    {
        [Required]
        public int StepId { get; set; }

        public string StepName { get; set; }
        public string StatusName { get; set; }
        public string ActionName { get; set; }
        public string PostStatusName { get; set; }
        public string PostProcess { get; set; }
        public int SkipCount { get; set; }

        [Required, Range(1,int.MaxValue)] 
        public int MaxResultCount { get; set; }

        public string Sorting { get; set; }
    }
}
