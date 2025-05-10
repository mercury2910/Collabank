using Abp.Authorization;
using Abp.Configuration;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Consts;
using Common.gAMSPro.Core.Authorization;
using Common.gAMSPro.Settings.Dto;
using Core.gAMSPro;
using System.Threading.Tasks;

namespace Common.gAMSPro.Settings
{
	[AbpAuthorize]
    public class SettingAppService : gAMSProCoreAppServiceBase, ISettingAppService
    {
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Settings, gAMSProCorePermissions.Action.Approve)]

        public async Task<SettingDto> GetAllAppSetting()
        {
            var setting = new SettingDto();
            setting.DefaultRecordsCountPerPage = await SettingManager.GetSettingValueAsync<int>(SettingConsts.DefaultRecordsCountPerPage);
            return setting;
        }
    }
}
