using Abp.Modules;
using Abp.Reflection.Extensions;

namespace Collateral.gAMSPro.Web.Core
{
    public class gAMSProcollateralWebCoreModule : AbpModule
    {
        public gAMSProcollateralWebCoreModule() { }

        public override void Initialize()
        {

        }

        public override void PreInitialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(gAMSProcollateralWebCoreModule).GetAssembly());
        }
    }
}
