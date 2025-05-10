using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.Status.Dto
{
    public class StatusListFilterDto : IPagedAndSortedResultRequest
    {
        public string StatusName { get; set; }
        public string StatusCode { get; set; }
        public string RecordStatus { get; set; }
        public string AuthStatus { get; set; }
        public int SkipCount { get; set; }

        [Required, Range(1, int.MaxValue)]
        public int MaxResultCount { get; set; }

        public string Sorting { get; set; }
    }
}
