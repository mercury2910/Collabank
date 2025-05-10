using Microsoft.Extensions.Configuration;

namespace GSOFTcore.gAMSPro.Configuration
{
    public interface IAppConfigurationAccessor
    {
        IConfigurationRoot Configuration { get; }
    }
}
