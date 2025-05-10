using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;


namespace Collateral.gAMSPro.ActionRoles.Dto
{
    public class ActionRoleFilterDto : IPagedAndSortedResultRequest
    {
        [Required]
        public int ActionId { get; set; }

        public string RoleName { get; set; }
        public string Description { get; set; }
        public int SkipCount { get; set; }

        [Required, Range(1,int.MaxValue)] 
        public int MaxResultCount { get; set; }

        public string Sorting { get; set; }
    }
}
