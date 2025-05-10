using Newtonsoft.Json;
using System;

namespace Collateral.gAMSPro.ActionRoles.Dto
{
    public class GetActionRoleDto
    {
        public int Id { get; set; }
        public string RoleName { get; set; }
        public string Description { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime? LastModificationTime { get; set; }

        [JsonIgnore]
        public int TotalCount { get; set; }
    }
}
