using Abp.Dependency;
using GSOFTcore.gAMSPro.Configuration;
using GSOFTcore.gAMSPro.Url;

namespace GSOFTcore.gAMSPro.Web.Url
{
    public class WebUrlService : WebUrlServiceBase, IWebUrlService, ITransientDependency
    {
        public WebUrlService(
            IAppConfigurationAccessor configurationAccessor) :
            base(configurationAccessor)
        {
        }

        public override string WebSiteRootAddressFormatKey => "App:ClientRootAddress";
        public override string ServerRootAddressFormatKey => "App:ServerRootAddress";
    }
}
