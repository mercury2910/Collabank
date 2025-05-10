using Abp.Application.Services.Dto;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace Collateral.gAMSPro.RequestTypes.Dto
{
    public class RequestTypeFilterDto : IPagedAndSortedResultRequest
    {
        public string ReqTypeName { get; set; }
        public string ReqTypeCode { get; set; }
        public string ResultType { get; set; }
        public string RecordStatus { get; set; }
        public string AuthStatus { get; set; }
        public int SkipCount { get; set; }

        [Required, Range(1,int.MaxValue)] 
        public int MaxResultCount { get; set; }

        public string Sorting { get; set; }
    }
}
