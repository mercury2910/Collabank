using Abp.Application.Services.Dto;
using Abp.Domain.Entities.Auditing;
using System;

namespace GSOFTcore.gAMSPro.Authorization.Roles.Dto
{
    public class RoleListDto : EntityDto, IHasCreationTime
    {
        public string Name { get; set; }

        public string DisplayName { get; set; }

        public bool IsStatic { get; set; }

        public bool IsDefault { get; set; }

        public DateTime CreationTime { get; set; }
        public DateTime LastModificationTime { get; set; }
        public string CreatorUser { get; set; }
        public string LastModifierUser { get; set; }
    }
}