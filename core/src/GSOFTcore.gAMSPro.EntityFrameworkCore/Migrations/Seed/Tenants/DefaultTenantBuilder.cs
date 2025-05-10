using Abp.MultiTenancy;
using GSOFTcore.gAMSPro.Editions;
using GSOFTcore.gAMSPro.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace GSOFTcore.gAMSPro.Migrations.Seed.Tenants
{
    public class DefaultTenantBuilder
    {
        private readonly gAMSProDbContext _context;

        public DefaultTenantBuilder(gAMSProDbContext context)
        {
            _context = context;
        }

        public void Create()
        {
            CreateDefaultTenant();
        }

        private void CreateDefaultTenant()
        {
            //Default tenant
            try
            {
                var defaultTenant = _context.Tenants.IgnoreQueryFilters().FirstOrDefault(t => t.TenancyName == MultiTenancy.Tenant.DefaultTenantName);
                if (defaultTenant == null)
                {
                    defaultTenant = new MultiTenancy.Tenant(AbpTenantBase.DefaultTenantName, AbpTenantBase.DefaultTenantName);

                    var defaultEdition = _context.Editions.IgnoreQueryFilters().FirstOrDefault(e => e.Name == EditionManager.DefaultEditionName);
                    if (defaultEdition != null)
                    {
                        defaultTenant.EditionId = defaultEdition.Id;
                    }

                    _context.Tenants.Add(defaultTenant);
                    _context.SaveChanges();
                }
            }
            catch
            {

            }
        }
    }
}
