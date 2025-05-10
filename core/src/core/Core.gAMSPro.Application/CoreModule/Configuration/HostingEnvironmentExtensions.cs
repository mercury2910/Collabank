using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;


namespace Core.gAMSPro.Configuration
{
    public static class HostingEnvironmentExtensions
    {
        public static IConfigurationRoot GetAppConfiguration(this IHostingEnvironment env)
        {
            return gAMSProConfigurations.Get(env.ContentRootPath, env.EnvironmentName, env.IsDevelopment());
        }
    }
}
