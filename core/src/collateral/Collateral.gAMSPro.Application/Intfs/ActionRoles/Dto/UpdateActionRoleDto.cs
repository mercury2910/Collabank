using Abp.Domain.Entities.Auditing;
using System;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.ActionRoles.Dto
{
    public class UpdateActionRoleDto : IHasCreationTime, IHasModificationTime
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public int ActionId { get; set; }

        [Required]
        public int RoleId { get; set; }

        public string Description { get; set; }

        public DateTime CreationTime { get; set; } = DateTime.Now;
        public DateTime? LastModificationTime { get; set; } = DateTime.Now;
    }
}
