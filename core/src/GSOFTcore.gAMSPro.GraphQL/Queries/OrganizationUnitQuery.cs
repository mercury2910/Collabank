using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Organizations;
using GraphQL.Types;
using GSOFTcore.gAMSPro.Authorization;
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
    public class OrganizationUnitQuery : gAMSProQueryBase<ListGraphType<OrganizationUnitType>, List<OrganizationUnitDto>>
    {
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;

        public static class Args
        {
            public const string Id = "id";
            public const string TenantId = "tenantId";
            public const string Code = "code";
        }

        public OrganizationUnitQuery(IRepository<OrganizationUnit, long> organizationUnitRepository)
            : base("organizationUnits", new Dictionary<string, Type>
            {
                {Args.Id, typeof(IdGraphType)},
                {Args.TenantId, typeof(IntGraphType)},
                {Args.Code, typeof(StringGraphType)}
            })
        {
            _organizationUnitRepository = organizationUnitRepository;
        }

        [AbpAuthorize(AppPermissions.Pages_Administration_OrganizationUnits)]
        protected override async Task<List<OrganizationUnitDto>> Resolve(ResolveFieldContext<object> context)
        {
            var query = _organizationUnitRepository.GetAll().AsNoTracking();

            context
                .ContainsArgument<long>(Args.Id, id => query = query.Where(o => o.Id == id))
                .ContainsArgument<int?>(Args.TenantId, tenantId => query = query.Where(o => o.TenantId == tenantId.Value))
                .ContainsArgument<string>(Args.Code, code => query = query.Where(o => o.Code == code));


            return query.Select(x => new OrganizationUnitDto()
            {
                Code = x.Code,
                DisplayName = x.DisplayName,
                Id = x.Id,
                TenantId = x.TenantId
            }).ToList();
        }
    }
}