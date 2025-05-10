using Abp.Dependency;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.UiCustomization
{
    public interface IUiThemeCustomizerFactory : ISingletonDependency
    {
        Task<IUiCustomizer> GetCurrentUiCustomizer();

        IUiCustomizer GetUiCustomizer(string theme);
    }
}