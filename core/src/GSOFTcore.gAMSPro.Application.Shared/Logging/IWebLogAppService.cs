using Abp.Application.Services;
using GSOFTcore.gAMSPro.Dto;
using GSOFTcore.gAMSPro.Logging.Dto;

namespace GSOFTcore.gAMSPro.Logging
{
    public interface IWebLogAppService : IApplicationService
    {
        GetLatestWebLogsOutput GetLatestWebLogs();

        FileDto DownloadWebLogs();
    }
}
