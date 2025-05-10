using Abp.Domain.Entities.Auditing;
using System;

namespace Collateral.gAMSPro.ActionRoles.Dto
{
    /// <summary>
    /// <see cref="Collateral.gAMSPro.Models.TSDB_ACTION_ROLE"/>
    /// </summary>

    public class ActionRoleEntity : IHasCreationTime, IHasModificationTime
    {
        public int Id { get; set; }
        public int ActionId { get; set; }
        public int RoleId { get; set; }
        public string Description { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime? LastModificationTime { get; set; }
    }
}
