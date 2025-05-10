using Abp.Dapper;
using Abp.Dependency;
using Abp.EntityFrameworkCore.Configuration;
using Abp.IdentityServer4vNext;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Abp.Zero.EntityFrameworkCore;
using GSOFTcore.gAMSPro.Configuration;
using GSOFTcore.gAMSPro.Migrations.Seed;
using System;

namespace GSOFTcore.gAMSPro.EntityFrameworkCore
{
    [DependsOn(
        typeof(AbpZeroCoreEntityFrameworkCoreModule),
        typeof(gAMSProCoreModule),
        typeof(AbpZeroCoreEntityFrameworkCoreModule),
        typeof(AbpZeroCoreIdentityServervNextEntityFrameworkCoreModule),
        typeof(global::Core.gAMSPro.gAMSProCoreModule),
        typeof(global::Common.gAMSPro.gAMSProCommonModule),
        typeof(AbpDapperModule)
        )]
    public class gAMSProEntityFrameworkCoreModule : AbpModule
    {
        /* Used it tests to skip dbcontext registration, in order to use in-memory database of EF Core */
        public bool SkipDbContextRegistration { get; set; }

        public bool SkipDbSeed { get; set; }

        public override void PreInitialize()
        {
            if (!SkipDbContextRegistration)
            {
                Configuration.Modules.AbpEfCore().AddDbContext<gAMSProDbContext>(options =>
                {
                    if (options.ExistingConnection != null)
                    {
                        gAMSProDbContextConfigurer.Configure(options.DbContextOptions, options.ExistingConnection);
                    }
                    else
                    {
                        gAMSProDbContextConfigurer.Configure(options.DbContextOptions, options.ConnectionString);
                    }
                });
            }


            // Uncomment below line to write change logs for the entities below:
            //Configuration.EntityHistory.Selectors.Add("gAMSProEntities", EntityHistoryHelper.TrackedTypes);
            //Configuration.CustomConfigProviders.Add(new EntityHistoryConfigProvider(Configuration));
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(gAMSProEntityFrameworkCoreModule).GetAssembly());
        }

        public override void PostInitialize()
        {
            var configurationAccessor = IocManager.Resolve<IAppConfigurationAccessor>();

            using (var scope = IocManager.CreateScope())
            {
                if (!SkipDbSeed && scope.Resolve<DatabaseCheckHelper>().Exist(configurationAccessor.Configuration["ConnectionStrings:Default"]))
                {
                    SeedHelper.SeedHostDb(IocManager);
                }
            }
        }
    }
}
