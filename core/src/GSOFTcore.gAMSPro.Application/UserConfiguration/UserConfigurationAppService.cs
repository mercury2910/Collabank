using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Features;
using Abp.Application.Navigation;
using Abp.Authorization;
using Abp.Configuration;
using Abp.Configuration.Startup;
using Abp.Localization;
using Abp.Runtime.Session;
using Abp.Timing;
using Abp.Timing.Timezone;
using Abp.Web.Models.AbpUserConfiguration;
using Abp.Web.Security.AntiForgery;
using System.Linq;
using Abp.Dependency;
using Abp.Extensions;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using GSOFTcore.gAMSPro.Helper;
using static Core.gAMSPro.Consts.SettingConsts;
using GSOFTcore.gAMSPro.ProcedureHelpers;
using Abp.Domain.Repositories;
using GSOFTcore.gAMSPro.Authorization.Users;
using Microsoft.EntityFrameworkCore;

namespace GSOFTcore.gAMSPro.UserConfiguration
{
	public class UserConfigurationAppService : IUserConfigurationAppService
	{
		private readonly IAbpStartupConfiguration _startupConfiguration;

		protected IMultiTenancyConfig MultiTenancyConfig { get; }
		protected ILanguageManager LanguageManager { get; }
		protected ILocalizationManager LocalizationManager { get; }
		protected IFeatureManager FeatureManager { get; }
		protected IFeatureChecker FeatureChecker { get; }
		protected IPermissionManager PermissionManager { get; }
		protected IUserNavigationManager UserNavigationManager { get; }
		protected ISettingDefinitionManager SettingDefinitionManager { get; }
		protected ISettingManager SettingManager { get; }
		protected IAbpAntiForgeryConfiguration AbpAntiForgeryConfiguration { get; }
		protected IAbpSession AbpSession { get; }
		protected IPermissionChecker PermissionChecker { get; }
		protected Dictionary<string, object> CustomDataConfig { get; }
		protected IDetailLoggerHelper detailLoggerHelper;

		private readonly IIocResolver _iocResolver;
		protected IStoreProcedureProvider storeProcedureProvider;

		public UserConfigurationAppService(
			IMultiTenancyConfig multiTenancyConfig,
			ILanguageManager languageManager,
			ILocalizationManager localizationManager,
			IFeatureManager featureManager,
			IFeatureChecker featureChecker,
			IPermissionManager permissionManager,
			IUserNavigationManager userNavigationManager,
			ISettingDefinitionManager settingDefinitionManager,
			ISettingManager settingManager,
			IAbpAntiForgeryConfiguration abpAntiForgeryConfiguration,
			IAbpSession abpSession,
			IPermissionChecker permissionChecker,
			IIocResolver iocResolver,
			IDetailLoggerHelper detailLoggerHelper,
			IAbpStartupConfiguration startupConfiguration,
			IRepository<User, long> userRepository)
		{
			MultiTenancyConfig = multiTenancyConfig;
			LanguageManager = languageManager;
			LocalizationManager = localizationManager;
			FeatureManager = featureManager;
			FeatureChecker = featureChecker;
			PermissionManager = permissionManager;
			UserNavigationManager = userNavigationManager;
			SettingDefinitionManager = settingDefinitionManager;
			SettingManager = settingManager;
			AbpAntiForgeryConfiguration = abpAntiForgeryConfiguration;
			AbpSession = abpSession;
			PermissionChecker = permissionChecker;
			_iocResolver = iocResolver;
			_startupConfiguration = startupConfiguration;
			this.detailLoggerHelper = detailLoggerHelper;
			storeProcedureProvider = IocManager.Instance.Resolve<IStoreProcedureProvider>();

			CustomDataConfig = new Dictionary<string, object>();
			this.userRepository = userRepository;
		}

		public AbpUserLocalizationConfigDto GetAllLanguages()
		{
			return GetUserLocalizationConfig();
		}

		public virtual async Task<AbpUserConfigurationDto> GetAll()
		{
			var key = detailLoggerHelper.StartLog("UserConfiguration/GetAll");
			var result = new AbpUserConfigurationDto();

			result.MultiTenancy = GetUserMultiTenancyConfig();
			detailLoggerHelper.ActionLog(key, "MultiTenancy");
			result.Session = GetUserSessionConfig();
			detailLoggerHelper.ActionLog(key, "Session");
			result.Features = await GetUserFeaturesConfig();
			detailLoggerHelper.ActionLog(key, "Features");
			result.Auth = await GetUserAuthConfig();
			detailLoggerHelper.ActionLog(key, "Auth");
			result.Nav = await GetUserNavConfig();
			detailLoggerHelper.ActionLog(key, "Nav");
			result.Setting = await GetUserSettingConfig();
			detailLoggerHelper.ActionLog(key, "Setting");
			result.Clock = GetUserClockConfig();
			detailLoggerHelper.ActionLog(key, "Clock");
			result.Timing = await GetUserTimingConfig();
			detailLoggerHelper.ActionLog(key, "Timing");
			result.Security = GetUserSecurityConfig();
			detailLoggerHelper.ActionLog(key, "Security");
			result.Custom = _startupConfiguration.GetCustomConfig();
			detailLoggerHelper.ActionLog(key, "Custom");
			result.Localization = GetUserLocalizationConfig();
			detailLoggerHelper.ActionLog(key, "Localization");

			detailLoggerHelper.EndLog(key);

			//TIENLEE 11-06-2022
			result.Security = null;

			//result.Features = null;
			result.Nav = null;
			//----------------
			var dic = new Dictionary<string, string>();
			var add = result.Setting.Values.Where(x => x.Key == "recaptcha.sitekey" || x.Key.Contains("App") ||
			x.Key.Contains("gAMSProCore.DefaultRecordsCountPerPage") || x.Key.Contains("gAMSProCore.IsResponsive") || x.Key.Contains("gAMSProCore.PredefinedRecordsCountPerPage") ||
			x.Key.Contains("gAMSProCore.ResizableColumns") || x.Key.Contains("gAMSProCore.DateTimeFormatClient") || x.Key.Contains("gAMSProCore.DatePickerDisplayFormat") ||
			x.Key.Contains("gAMSProCore.DatePickerValueFormat") || x.Key.Contains("gAMSProCore.LanguageComboboxEnable") || x.Key.Contains("gAMSProCore.TimeShowSuccessMessage") ||
			x.Key.Contains("gAMSProCore.TimeShowWarningMessage") || x.Key.Contains("gAMSProCore.TimeShowErrorMessage") || x.Key.Contains("gAMSProCore.LoginMethod") ||
			x.Key.Contains("gAMSProCore.LogoLogin") || x.Key.Contains("gAMSProCore.WebLogo"));
			var gAMSProCore = result.Setting.Values.Where(x => x.Key == "gAMSProCore");


			//dic.Add("gAMSProCore.DefaultRecordsCountPerPage", @"15");
			//dic.Add("gAMSProCore.IsResponsive", @"True");
			//dic.Add("gAMSProCore.PredefinedRecordsCountPerPage", @"[2, 5, 10, 25, 50,100,150,200]");
			//dic.Add("gAMSProCore.ResizableColumns", @"True");

			//dic.Add("gAMSProCore.DateTimeFormatClient", @"YYYY-MM-DDTHH:mm:ss+07:00");
			//dic.Add("gAMSProCore.DatePickerDisplayFormat", @"d/m/Y");
			//dic.Add("gAMSProCore.DatePickerValueFormat", @"Y/m/d");
			//dic.Add("gAMSProCore.LanguageComboboxEnable", @"False");
			//dic.Add("gAMSProCore.TimeShowSuccessMessage", @"0");
			//dic.Add("gAMSProCore.TimeShowWarningMessage", @"0");
			//dic.Add("gAMSProCore.TimeShowErrorMessage", @"0");
			//dic.Add("gAMSProCore.LoginMethod", @"Normal");

			//dic.Add("gAMSProCore.DefaultRecordsCountPerPage", @"15");
			//dic.Add("gAMSProCore.IsResponsive", @"True");
			//dic.Add("gAMSProCore.PredefinedRecordsCountPerPage", @"[2, 5, 10, 25, 50,100,150,200]");
			//dic.Add("gAMSProCore.ResizableColumns", @"True");
			//dic.Add("gAMSProCore.PhoneNumberRegexValidation", @"^[0-9\-\+]{9,15}$");
			//dic.Add("gAMSProCore.DateTimeFormatClient", @"YYYY-MM-DDTHH:mm:ss+07:00");
			//dic.Add("gAMSProCore.DatePickerDisplayFormat", @"d/m/Y");
			//dic.Add("gAMSProCore.DatePickerValueFormat", @"Y/m/d");
			//dic.Add("gAMSProCore.LanguageComboboxEnable", @"False");
			//dic.Add("gAMSProCore.TimeShowSuccessMessage", @"0");
			//dic.Add("gAMSProCore.TimeShowWarningMessage", @"0");
			//dic.Add("gAMSProCore.TimeShowErrorMessage", @"0");
			//dic.Add("gAMSProCore.EmailRegexValidation", @"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$");
			//dic.Add("gAMSProCore.CodeNumberRegexValidation",@"");
			////dic.Add("gAMSProCore.NumberPlateRegexValidation", @"^[a-zA-Z0-9\s-.]{1,}$");
			////dic.Add("gAMSProCore.TaxNoRegexValidation", @" ^[0 - 9a - zA - Z -, ( ), (,), -,.]{ 0,34}$");
			////dic.Add("gAMSProCore.FullNameRegexValidation", @"^[0-9a-zA-Z-,( ),(,),-,.]{0,34}$");
			////dic.Add("gAMSProCore.MaxLenghtRegexValidation", @"15");
			////dic.Add("gAMSProCore.SearchMenuVisible", @"True");
			////dic.Add("gAMSProCore.MaxQuantityNumber", @"1000000");
			////dic.Add("gAMSProCore.MaxFilenameLength", @"50");
			//dic.Add("gAMSProCore.DateReportDisplayFormat", @"DD/MM/YYYY");
			//dic.Add("gAMSProCore.CoreNoteRegexValidation", @"^[A-Za-z0-9.\-,\s]{1,}$");
			//dic.Add("gAMSProCore.LoginMethod",@"Normal");
			//dic.Add("gAMSProCore.Wtrealm",@"abcdd");
			//dic.Add("gAMSProCore.MetadataAddress", @"abc");
			//dic.Add("gAMSProCore.EmailActivationEnable",@"False");
			//dic.Add("gAMSProCore.FogotPasswordEnable", @"False");
			//dic.Add("gAMSProCore.LogoLogin", @"/logo/web_logo_login.png?v=bed133a1-9ecf-4d57-abbf-65cce2ca776b");
			//dic.Add("gAMSProCore.AssetTypeCamera",@"0");
			//dic.Add("gAMSProCore.MaxImagePicker", @"5");

			foreach (var temp in add)
			{
				temp.Value.Replace(@"Microsoft.AspNetCore.Http.Internal.FormFile", "");
				if (temp.Key.Contains("LogoLogin") || temp.Key.Contains("WebLogo"))
				{
					if (temp.Value.Contains("web_logo_login.web_logo_login."))
					{
						string value = "";
						int i = value.IndexOf(".");
						value = value.Substring(i + 1, value.Length - i - 1);

						dic.Add(temp.Key, value);
					}
					else
					{
						dic.Add(temp.Key, temp.Value);
					}
				}
				else
					dic.Add(temp.Key, temp.Value);
			}
			result.Setting.Values = dic;

			//----------------
			result.Localization.Sources = null;


			if (AbpSession.UserId == null)
			{
				result.Localization.Languages = null;
				result.Custom = null;
			}

			return result;
		}

		protected virtual AbpMultiTenancyConfigDto GetUserMultiTenancyConfig()
		{
			return new AbpMultiTenancyConfigDto
			{
				IsEnabled = MultiTenancyConfig.IsEnabled
			};
		}

		protected virtual AbpUserSessionConfigDto GetUserSessionConfig()
		{
			return new AbpUserSessionConfigDto
			{
				UserId = AbpSession.UserId,
				TenantId = AbpSession.TenantId,
				ImpersonatorUserId = AbpSession.ImpersonatorUserId,
				ImpersonatorTenantId = AbpSession.ImpersonatorTenantId,
				MultiTenancySide = AbpSession.MultiTenancySide
			};
		}
		private readonly IRepository<User, long> userRepository;

		protected virtual AbpUserLocalizationConfigDto GetUserLocalizationConfig()
		{
			var currentCulture = CultureInfo.CurrentUICulture;
			var languages = LanguageManager.GetLanguages();

			var config = new AbpUserLocalizationConfigDto
			{
				CurrentCulture = new AbpUserCurrentCultureConfigDto
				{
					Name = currentCulture.Name,
					DisplayName = currentCulture.DisplayName
				},
				Languages = languages.ToList()
			};

			if (languages.Count > 0)
			{
				config.CurrentLanguage = LanguageManager.CurrentLanguage;
			}

			Abp.Localization.Sources.ILocalizationSource[] sources = LocalizationManager.GetAllSources().OrderBy(s => s.Name).ToArray();
			config.Sources = sources.Select(s => new AbpLocalizationSourceDto
			{
				Name = s.Name,
				Type = s.GetType().Name
			}).ToList();

			config.Values = new Dictionary<string, Dictionary<string, string>>();
			var currentUserLanguage = "";
			if (AbpSession.UserId.HasValue)
			{
				var userQuery = userRepository.GetAll().IgnoreQueryFilters();
				var currentLanguage = userQuery.Where(u => u.Id.Equals(AbpSession.UserId)).FirstOrDefault();
				currentUserLanguage = currentLanguage.UserCurrentLanguage;
				foreach (var source in sources)
				{

					//var stringValues = source.GetAllStrings(currentCulture).OrderBy(s => s.Name).ToList();
					var stringValues = source.GetAllStrings().OrderBy(s => s.Name).ToList();
					var stringValues2 = stringValues.Where(u => u.CultureInfo.Name.Equals(currentUserLanguage)).ToList();
					var stringDictionary = stringValues2
						.ToDictionary(_ => _.Name, _ => _.Value);
					config.Values.Add(source.Name, stringDictionary);
					//var stringt = source.GetAllStrings();
				}
			}
			else
			{
				foreach (var source in sources)
				{

					//var stringValues = source.GetAllStrings(currentCulture).OrderBy(s => s.Name).ToList();
					var stringValues = source.GetAllStrings(currentCulture).OrderBy(s => s.Name).ToList();
					var stringDictionary = stringValues
						.ToDictionary(_ => _.Name, _ => _.Value);
					config.Values.Add(source.Name, stringDictionary);
					//var stringt = source.GetAllStrings();
				}
			}
			return config;
		}

		protected virtual async Task<AbpUserFeatureConfigDto> GetUserFeaturesConfig()
		{
			var config = new AbpUserFeatureConfigDto()
			{
				AllFeatures = new Dictionary<string, AbpStringValueDto>()
			};

			var allFeatures = FeatureManager.GetAll().ToList();

			if (AbpSession.TenantId.HasValue)
			{
				var currentTenantId = AbpSession.GetTenantId();
				foreach (var feature in allFeatures)
				{
					var value = await FeatureChecker.GetValueAsync(currentTenantId, feature.Name);
					config.AllFeatures.Add(feature.Name, new AbpStringValueDto
					{
						Value = value
					});
				}
			}
			else
			{
				foreach (var feature in allFeatures)
				{
					config.AllFeatures.Add(feature.Name, new AbpStringValueDto
					{
						Value = feature.DefaultValue
					});
				}
			}

			return config;
		}

		protected virtual async Task<AbpUserAuthConfigDto> GetUserAuthConfig()
		{
			var config = new AbpUserAuthConfigDto();

			var allPermissionNames = PermissionManager.GetAllPermissions(false).Select(p => p.Name).ToList();
			var grantedPermissionNames = new List<string>();

			if (AbpSession.UserId.HasValue)
			{
				foreach (var permissionName in allPermissionNames)
				{
					if (await PermissionChecker.IsGrantedAsync(permissionName))
					{
						grantedPermissionNames.Add(permissionName);
					}
				}
			}

			config.AllPermissions = allPermissionNames.ToDictionary(permissionName => permissionName, permissionName => "true");
			config.GrantedPermissions = grantedPermissionNames.ToDictionary(permissionName => permissionName, permissionName => "true");

			return config;
		}

		protected virtual async Task<AbpUserNavConfigDto> GetUserNavConfig()
		{
			var userMenus = await UserNavigationManager.GetMenusAsync(AbpSession.ToUserIdentifier());
			return new AbpUserNavConfigDto
			{
				Menus = userMenus.ToDictionary(userMenu => userMenu.Name, userMenu => userMenu)
			};
		}

		protected virtual async Task<AbpUserSettingConfigDto> GetUserSettingConfig()
		{
			var config = new AbpUserSettingConfigDto
			{
				Values = new Dictionary<string, string>()
			};

			var settingDefinitions = SettingDefinitionManager
				.GetAllSettingDefinitions();

			using (var scope = _iocResolver.CreateScope())
			{
				foreach (var settingDefinition in settingDefinitions)
				{
					if (!await settingDefinition.ClientVisibilityProvider.CheckVisible(scope))
					{
						continue;
					}

					var settingValue = await SettingManager.GetSettingValueAsync(settingDefinition.Name);
					config.Values.Add(settingDefinition.Name, settingValue);
				}
			}
			var assetTypeCamera = await storeProcedureProvider
				.GetResultValueFromStore("ABP_SETTING_ByName", new
				{
					p_NAME = WebConsts.AssetTypeCamera
				});
			if (assetTypeCamera != null)
			{
				config.Values.Add(WebConsts.AssetTypeCamera, assetTypeCamera["Value"].ToString());
			}
			var maxImage = await storeProcedureProvider
			  .GetResultValueFromStore("ABP_SETTING_ByName", new
			  {
				  p_NAME = WebConsts.MaxImagePicker
			  });
			if (maxImage != null)
			{
				config.Values.Add(WebConsts.MaxImagePicker, maxImage["Value"].ToString());
			}
			return config;
		}

		protected virtual AbpUserClockConfigDto GetUserClockConfig()
		{
			return new AbpUserClockConfigDto
			{
				Provider = Clock.Provider.GetType().Name.ToCamelCase()
			};
		}

		protected virtual async Task<AbpUserTimingConfigDto> GetUserTimingConfig()
		{
			var timezoneId = await SettingManager.GetSettingValueAsync(TimingSettingNames.TimeZone);
			var timezone = TimezoneHelper.FindTimeZoneInfo(timezoneId);

			return new AbpUserTimingConfigDto
			{
				TimeZoneInfo = new AbpUserTimeZoneConfigDto
				{
					Windows = new AbpUserWindowsTimeZoneConfigDto
					{
						TimeZoneId = timezoneId,
						BaseUtcOffsetInMilliseconds = timezone.BaseUtcOffset.TotalMilliseconds,
						CurrentUtcOffsetInMilliseconds = timezone.GetUtcOffset(Clock.Now).TotalMilliseconds,
						IsDaylightSavingTimeNow = timezone.IsDaylightSavingTime(Clock.Now)
					},
					Iana = new AbpUserIanaTimeZoneConfigDto
					{
						TimeZoneId = TimezoneHelper.WindowsToIana(timezoneId)
					}
				}
			};
		}

		protected virtual AbpUserSecurityConfigDto GetUserSecurityConfig()
		{
			return new AbpUserSecurityConfigDto
			{
				AntiForgery = new AbpUserAntiForgeryConfigDto
				{
					TokenCookieName = AbpAntiForgeryConfiguration.TokenCookieName,
					TokenHeaderName = AbpAntiForgeryConfiguration.TokenHeaderName
				}
			};
		}
	}
}
