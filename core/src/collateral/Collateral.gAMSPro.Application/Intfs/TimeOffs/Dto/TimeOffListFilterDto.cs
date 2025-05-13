using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.TimeOffs.Dto
{
    public class TimeOffListFilterDto : IPagedAndSortedResultRequest
    {
        public string TimeOffCode { get; set; }
        public string EmployeeCode { get; set; }
        public string RecordStatus { get; set; }
        public string AuthStatus { get; set; }
        public int SkipCount { get; set; }

        [Required, Range(1, int.MaxValue)]
        public int MaxResultCount { get; set; }

        public string Sorting { get; set; }
    }
}
