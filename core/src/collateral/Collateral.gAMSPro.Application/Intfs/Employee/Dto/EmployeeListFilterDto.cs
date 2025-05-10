using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.Employee.Dto
{
    public class EmployeeListFilterDto : IPagedAndSortedResultRequest
    {
        public int? ClusterId { get; set; }
        public int? UnitId { get; set; }
        public string Username { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string PhoneNumber { get; set; }
        public string Title { get; set; }
        public string BranchName { get; set; }
        public string DepName { get; set; }
        public string UnitName { get; set; }
        public string ClusterName { get; set; }
        public string RecordStatus { get; set; }
        public string AuthStatus { get; set; }
        public string RoleName { get; set; }
        public int SkipCount { get; set; }

        [Required, Range(1, int.MaxValue)]
        public int MaxResultCount { get; set; }

        public string Sorting { get; set; }
    }
}
