using Abp.Authorization;
using GraphQL.Types;
using GSOFTcore.gAMSPro.Authorization;
using GSOFTcore.gAMSPro.Authorization.Roles;
using GSOFTcore.gAMSPro.Core.Base;
using GSOFTcore.gAMSPro.Core.Extensions;
using GSOFTcore.gAMSPro.Dto;
using GSOFTcore.gAMSPro.Types;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Queries
{
    public class RoleQuery : gAMSProQueryBase<ListGraphType<RoleType>, List<RoleDto>>
    {
        private readonly RoleManager _roleManager;

        public static class Args
        {
            public const string Id = "id";
            public const string TenantId = "tenantId";
            public const string Name = "name";
        }

        public RoleQuery(RoleManager roleManager)
            : base("roles", new Dictionary<string, Type>
                {
                    {Args.Id, typeof(IdGraphType)},
                    {Args.TenantId, typeof(IntGraphType)},
                    {Args.Name, typeof(StringGraphType)}
                }
            )
        {
            _roleManager = roleManager;
        }

        protected override async Task<List<RoleDto>> Resolve(ResolveFieldContext<object> context)
        {
            var query = _roleManager.Roles.AsNoTracking();

            context
                .ContainsArgument<int>(Args.Id, id => query = query.Where(r => r.Id == id))
                .ContainsArgument<string>(Args.TenantId, name => query = query.Where(r => r.Name == name))
                .ContainsArgument<int?>(Args.Name, tenantId => query = query.Where(r => r.TenantId == tenantId.Value));

            return query.Select(x => new RoleDto()
            {
                CreationTime = x.CreationTime,
                TenantId = x.TenantId,
                Id = x.Id,
                DisplayName = x.DisplayName,
                CreatorUserId = x.CreatorUserId,
                IsDefault = x.IsDefault,
                IsStatic = x.IsStatic,
                LastModificationTime = x.LastModificationTime ?? DateTime.Today,
                LastModifierUserId = x.LastModifierUserId,
                Name = x.Name
            }).ToList();
        }
    }
}