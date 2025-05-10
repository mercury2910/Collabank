using Abp.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;


namespace Collateral.gAMSPro.Configuration
{
    public class gAMSProCollateralSettingProvider : SettingProvider
    {
        private readonly IConfigurationRoot _appConfiguration;

        public gAMSProCollateralSettingProvider(IHostingEnvironment env)
        {
            _appConfiguration = env.GetAppConfiguration();
        }

        public override IEnumerable<SettingDefinition> GetSettingDefinitions(SettingDefinitionProviderContext context)
        {
            return new List<SettingDefinition>();
        }
    }
}
