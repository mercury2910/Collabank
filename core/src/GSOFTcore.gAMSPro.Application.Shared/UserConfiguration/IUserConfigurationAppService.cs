using Abp.Application.Services;
using Abp.Web.Models.AbpUserConfiguration;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.UserConfiguration
{
	public interface IUserConfigurationAppService : IApplicationService
	{
		Task<AbpUserConfigurationDto> GetAll();
		AbpUserLocalizationConfigDto GetAllLanguages();
	}
}
