using Abp.Application.Services.Dto;
using System.Text.Json.Serialization;
using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace Collateral.gAMSPro.ProcessRequests.Dto
{
    public class ProcessRequestFilterDto : IPagedAndSortedResultRequest
    {
        public string ReqTypeName { get; set; }
        public string ReqCode { get; set; }
        public string StatusRack { get; set; }
        public string ProgressName { get; set; }
        public string Customer { get; set; }
        public string ReqUnitName { get; set; }
        public DateTime? ReceivingTimeMin { get; set; }
        public DateTime? ReceivingTimeMax { get; set; }
        public DateTime? ExecTimeMin { get; set; }
        public DateTime? ExecTimeMax { get; set; }
        public int SkipCount { get; set; }

        [Required, Range(1, int.MaxValue)]
        public int MaxResultCount { get; set; }

        public string Sorting { get; set; }
    }

    public class GetProcessRequestListFilterDto : ProcessRequestFilterDto
    {
        [JsonIgnore]
        public string Username { get; set; }

        [JsonIgnore]
        public string Access { get; set; }
    }
}
