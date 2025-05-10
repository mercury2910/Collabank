using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.Units.Dto
{
    public class UnitListFilterDto : IPagedAndSortedResultRequest
    {
        public int? ClusterId { get; set; }
        public string UnitName { get; set; }
        public string UnitCode { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string ClusterName { get; set; }
        public bool? HasCluster { get; set; }
        public string RecordStatus { get; set; }
        public string AuthStatus { get; set; }
        public int SkipCount { get; set; }

        [Required, Range(1, int.MaxValue)]
        public int MaxResultCount { get; set; }

        public string Sorting { get; set; }
    }
}
