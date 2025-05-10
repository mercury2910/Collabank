using Abp.Application.Services;
using GSOFTcore.gAMSPro.Install.Dto;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Install
{
    public interface IInstallAppService : IApplicationService
    {
        Task Setup(InstallDto input);

        AppSettingsJsonDto GetAppSettingsJson();

        CheckDatabaseOutput CheckDatabase();
    }
}