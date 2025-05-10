using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;


namespace Collateral.gAMSPro.Actions.Dto
{
    public class ActionFilterDto : IPagedAndSortedResultRequest
    {
        public string ActionName { get; set; }
        public string ActionCode { get; set; }
        public string RecordStatus { get; set; }
        public string AuthStatus { get; set; }
        public int SkipCount { get; set; }

        [Required, Range(1,int.MaxValue)] 
        public int MaxResultCount { get; set; }

        public string Sorting { get; set; }
    }
}
