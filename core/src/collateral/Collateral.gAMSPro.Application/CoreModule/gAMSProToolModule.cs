using Abp.Modules;
using Abp.Reflection.Extensions;

namespace Collateral.gAMSPro
{
    public class gAMSProcollateralModule : AbpModule
    {
        public gAMSProcollateralModule() { }

        public override void Initialize()
        {
        }

        public override void PreInitialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(gAMSProcollateralModule).GetAssembly());
        }
    }
}