using Abp.Domain.Entities.Auditing;
using System;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.ActionRoles.Dto
{
    public class CreateActionRoleDto : IHasCreationTime
    {
        [Required]
        public int ActionId { get; set; }

        [Required]
        public int RoleId { get; set; }

        public string Description { get; set; }
        public DateTime CreationTime { get; set; } = DateTime.Now;
    }
}
