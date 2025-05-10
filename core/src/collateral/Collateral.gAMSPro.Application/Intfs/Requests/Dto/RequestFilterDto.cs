using Abp.Application.Services.Dto;
using System;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.Requests.Dto
{
    public class RequestFilterDto : IPagedAndSortedResultRequest
    {
        public string ReqCode { get; set; }
        public string Customer { get; set; }
        public int? ReqTypeId { get; set; }
        public string ReqUnitId { get; set; }
        public string ExecUnitId { get; set; }
        public string ExecEmployeeId { get; set; }
        public int? ProgressId { get; set; }
        public string RecordStatus { get; set; }
        public string AuthStatus { get; set; }
        public DateTime? ReceivingTimeMin { get; set; }
        public DateTime? ReceivingTimeMax { get; set; }
        public DateTime? ExecTimeMin { get; set; }
        public DateTime? ExecTimeMax { get; set; }
        public DateTime? RequiredCompletionTimeMin { get; set; }
        public DateTime? RequiredCompletionTimeMax { get; set; }
        public int SkipCount { get; set; }

        [Required, Range(1, int.MaxValue)]
        public int MaxResultCount { get; set; }

        public string Sorting { get; set; }
    }

    public class GetRequestListFilterDto : RequestFilterDto
    {
        public string Username { get; set; }
        public string Access { get; set; }
    }
}
