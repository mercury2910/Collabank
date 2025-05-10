using Common.gAMSPro.Settings;
using Common.gAMSPro.Settings.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Common.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]
    public class SettingController : CoreAmsProControllerBase
    {
        ISettingAppService settingAppService;

        public SettingController(ISettingAppService settingAppService)
        {
            this.settingAppService = settingAppService;
        }

        [HttpGet]
        public async Task<SettingDto> GetAllAppSetting()
        {
            return await settingAppService.GetAllAppSetting();
        }
    }
}
