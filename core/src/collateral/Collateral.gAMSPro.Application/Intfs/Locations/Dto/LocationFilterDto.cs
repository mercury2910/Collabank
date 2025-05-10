using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.Locations.Dto
{
    public class LocationFilterDto : IPagedAndSortedResultRequest
    {
        public string LocationName { get; set; }
        public string LocationCode { get; set; }
        public string Address { get; set; }
        public string Coordinates { get; set; }
        public string RecordStatus { get; set; }
        public string AuthStatus { get; set; }
        public int SkipCount { get; set; }

        [Required, Range(1, int.MaxValue)]
        public int MaxResultCount { get; set; }

        public string Sorting { get; set; }
    }
}
