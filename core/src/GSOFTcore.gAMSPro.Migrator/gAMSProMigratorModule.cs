using Abp.AspNetZeroCore;
using Abp.Events.Bus;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Castle.MicroKernel.Registration;
using GSOFTcore.gAMSPro.Configuration;
using GSOFTcore.gAMSPro.EntityFrameworkCore;
using GSOFTcore.gAMSPro.Migrator.DependencyInjection;
using Microsoft.Extensions.Configuration;

namespace GSOFTcore.gAMSPro.Migrator
{
    [DependsOn(typeof(gAMSProEntityFrameworkCoreModule))]
    public class gAMSProMigratorModule : AbpModule
    {
        private readonly IConfigurationRoot _appConfiguration;

        public gAMSProMigratorModule(gAMSProEntityFrameworkCoreModule abpZeroTemplateEntityFrameworkCoreModule)
        {
            abpZeroTemplateEntityFrameworkCoreModule.SkipDbSeed = true;

            _appConfiguration = AppConfigurations.Get(
                typeof(gAMSProMigratorModule).GetAssembly().GetDirectoryPathOrNull()
            );
        }

        public override void PreInitialize()
        {
            Configuration.DefaultNameOrConnectionString = _appConfiguration.GetConnectionString(
                gAMSProConsts.ConnectionStringName
                );
            Configuration.Modules.AspNetZero().LicenseCode = _appConfiguration["AbpZeroLicenseCode"];

            Configuration.BackgroundJobs.IsJobExecutionEnabled = false;
            Configuration.ReplaceService(typeof(IEventBus), () =>
            {
                IocManager.IocContainer.Register(
                    Component.For<IEventBus>().Instance(NullEventBus.Instance)
                );
            });
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(gAMSProMigratorModule).GetAssembly());
            ServiceCollectionRegistrar.Register(IocManager);
        }
    }
}