using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.Reasons.Dto
{
    public class ReasonListFilterDto : IPagedAndSortedResultRequest
    {
        public string ReasonName { get; set; }
        public string ActionName { get; set; }
        public string RecordStatus { get; set; }
        public string AuthStatus { get; set; }
        public int SkipCount { get; set; }

        [Required, Range(1, int.MaxValue)]
        public int MaxResultCount { get; set; }

        public string Sorting { get; set; }
    }
}
