using Abp.Authorization;
using Abp.Configuration;
using Abp.Extensions;
using Abp.Net.Mail;
using Abp.Runtime.Security;
using Abp.Timing;
using Abp.Zero.Configuration;
using Core.gAMSPro.Consts;
using Core.gAMSPro.CoreModule.Consts;
using GSOFTcore.gAMSPro.Authorization;
using GSOFTcore.gAMSPro.Configuration.Dto;
using GSOFTcore.gAMSPro.Configuration.Host.Dto;
using GSOFTcore.gAMSPro.Editions;
using GSOFTcore.gAMSPro.Security;
using GSOFTcore.gAMSPro.Timing;
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Configuration.Host
{
    [AbpAuthorize(AppPermissions.Pages_Administration_Host_Settings)]
    public class HostSettingsAppService : SettingsAppServiceBase, IHostSettingsAppService
    {
        private readonly EditionManager _editionManager;
        private readonly ITimeZoneService _timeZoneService;
        private readonly ISettingDefinitionManager _settingDefinitionManager;

        public HostSettingsAppService(
            IEmailSender emailSender,
            EditionManager editionManager,
            ITimeZoneService timeZoneService,
            ISettingDefinitionManager settingDefinitionManager) : base(emailSender)
        {
            _editionManager = editionManager;
            _timeZoneService = timeZoneService;
            _settingDefinitionManager = settingDefinitionManager;
        }

        #region Get Settings

        public async Task<HostSettingsEditDto> GetAllSettings()
        {
            return new HostSettingsEditDto
            {
                General = await GetGeneralSettingsAsync(),
                TenantManagement = await GetTenantManagementSettingsAsync(),
                UserManagement = await GetUserManagementAsync(),
                Email = await GetEmailSettingsAsync(),
                Security = await GetSecuritySettingsAsync(),
                Billing = await GetBillingSettingsAsync(),
                OtherSettings = await GetOtherSettingsAsync(),
                UserLoginSettingEditDto = await GetUserLoginSettingEditAsync(),
                CommonSettingEditDto = await GetCommonSettingEditAsync(),
                LogoCompanySettingDto = await GetLogoCompanySettingEditAsync(),
                SftpSettingEditDto = await GetSftpSettingEditAsync()
            };
        }

        private async Task<SftpSettingEditDto> GetSftpSettingEditAsync()
        {
            return new SftpSettingEditDto()
            {
                SFTPUserName = await SettingManager.GetSettingValueAsync(SettingConsts.SFTPFileConsts.SFTPUserName),
                SFTPPassword = await SettingManager.GetSettingValueAsync(SettingConsts.SFTPFileConsts.SFTPPassword),
				SFTPTransferMode = await SettingManager.GetSettingValueAsync(SettingConsts.SFTPFileConsts.SFTPTransferMode),
                SFTPURL = await SettingManager.GetSettingValueAsync(SettingConsts.SFTPFileConsts.SFTPURL),
                SFTPSFilePath = await SettingManager.GetSettingValueAsync(SettingConsts.SFTPFileConsts.SFTPSFilePath),
                SFTPPortNumber = await SettingManager.GetSettingValueAsync(SettingConsts.SFTPFileConsts.SFTPPortNumber),
                SFTPProtocolType= await SettingManager.GetSettingValueAsync(SettingConsts.SFTPFileConsts.SFTPProtocolType),


                SFTP2UserName = await SettingManager.GetSettingValueAsync(SettingConsts.SFTPFileConsts.SFTPUserName),
                SFTP2Password = await SettingManager.GetSettingValueAsync(SettingConsts.SFTPFileConsts.SFTPPassword),
				SFTP2TransferMode = await SettingManager.GetSettingValueAsync(SettingConsts.SFTPFileConsts.SFTP2TransferMode),
                SFTP2URL = await SettingManager.GetSettingValueAsync(SettingConsts.SFTPFileConsts.SFTPURL),
                SFTP2SFilePath = await SettingManager.GetSettingValueAsync(SettingConsts.SFTPFileConsts.SFTPSFilePath),
                SFTP2PortNumber = await SettingManager.GetSettingValueAsync(SettingConsts.SFTPFileConsts.SFTPPortNumber),
                SFTP2ProtocolType = await SettingManager.GetSettingValueAsync(SettingConsts.SFTPFileConsts.SFTP2ProtocolType),

            };
        }

        private async Task<CommonSettingEditDto> GetCommonSettingEditAsync()
        {
            return new CommonSettingEditDto
            {
                DefaultRecordsCountPerPage = await SettingManager.GetSettingValueAsync(SettingConsts.WebConsts.DefaultRecordsCountPerPage),
                LanguageComboboxEnable = await SettingManager.GetSettingValueAsync<bool>(SettingConsts.WebConsts.LanguageComboboxEnable),
                PredefinedRecordsCountPerPage = await SettingManager.GetSettingValueAsync(SettingConsts.WebConsts.PredefinedRecordsCountPerPage),
                PhoneNumberRegexValidation = await SettingManager.GetSettingValueAsync(SettingConsts.WebConsts.PhoneNumberRegexValidation),
                DateTimeFormatClient = await SettingManager.GetSettingValueAsync(SettingConsts.WebConsts.DateTimeFormatClient),
                DatePickerDisplayFormat = await SettingManager.GetSettingValueAsync(SettingConsts.WebConsts.DatePickerDisplayFormat),
                DatePickerValueFormat = await SettingManager.GetSettingValueAsync(SettingConsts.WebConsts.DatePickerValueFormat),
                EmailRegexValidation = await SettingManager.GetSettingValueAsync(SettingConsts.WebConsts.EmailRegexValidation),
                CoreNoteRegexValidation = await SettingManager.GetSettingValueAsync(SettingConsts.WebConsts.CoreNoteRegexValidation),
                CodeNumberRegexValidation = await SettingManager.GetSettingValueAsync(SettingConsts.WebConsts.CodeNumberRegexValidation),
                NumberPlateRegexValidation = await SettingManager.GetSettingValueAsync(SettingConsts.WebConsts.NumberPlateRegexValidation),
                MaxQuantityNumber = await SettingManager.GetSettingValueAsync<int>(SettingConsts.WebConsts.MaxQuantityNumber),
                TaxNoRegexValidation = await SettingManager.GetSettingValueAsync(SettingConsts.WebConsts.TaxNoRegexValidation),
                FullNameRegexValidation = await SettingManager.GetSettingValueAsync(SettingConsts.WebConsts.FullNameRegexValidation),
                MaxLenghtRegexValidation = await SettingManager.GetSettingValueAsync(SettingConsts.WebConsts.MaxLenghtRegexValidation),
                TimeShowSuccessMessage = await SettingManager.GetSettingValueAsync<int>(SettingConsts.WebConsts.TimeShowSuccessMessage),
                TimeShowWarningMessage = await SettingManager.GetSettingValueAsync<int>(SettingConsts.WebConsts.TimeShowWarningMessage),
                TimeShowErrorMessage = await SettingManager.GetSettingValueAsync<int>(SettingConsts.WebConsts.TimeShowErrorMessage),
                SearchMenuVisible = await SettingManager.GetSettingValueAsync<bool>(SettingConsts.WebConsts.SearchMenuVisible),
                // khai bao them 2 bien kich thuoc file va phan mo rong cua file
                FileSizeAttach = await SettingManager.GetSettingValueAsync<int>(SettingConsts.WebConsts.FileSizeAttach),
                NumberOfFiles = await SettingManager.GetSettingValueAsync(SettingConsts.WebConsts.NumberOfFiles),
                MaxFilenameLength = await SettingManager.GetSettingValueAsync(SettingConsts.WebConsts.MaxFilenameLength),
                FileExtensionAttach = await SettingManager.GetSettingValueAsync(SettingConsts.WebConsts.FileExtensionAttach)
            };

        }

        private async Task<UserLoginSettingEditDto> GetUserLoginSettingEditAsync()
        {
            return new UserLoginSettingEditDto
            {
                AdfsMetadataAddress = await SettingManager.GetSettingValueAsync(SettingConsts.UserLoginConsts.AdfsMetadataAddress),
                AdfsWtrealm = await SettingManager.GetSettingValueAsync(SettingConsts.UserLoginConsts.AdfsWtrealm),
                LdapServerName = await SettingManager.GetSettingValueAsync(SettingConsts.UserLoginConsts.LdapServerName),
                LoginMethod = await SettingManager.GetSettingValueAsync(SettingConsts.UserLoginConsts.LoginMethod),
                EmailActivationEnable = await SettingManager.GetSettingValueAsync<bool>(SettingConsts.UserLoginConsts.EmailActivationEnable),
                FogotPasswordEnable = await SettingManager.GetSettingValueAsync<bool>(SettingConsts.UserLoginConsts.FogotPasswordEnable),
            };
        }

        private async Task<LogoCompanySettingDto> GetLogoCompanySettingEditAsync()
        {
            return new LogoCompanySettingDto
            {
                LoginLogo = await SettingManager.GetSettingValueAsync(SettingConsts.WebLogoConsts.LogoLogin),
                WebLogo = await SettingManager.GetSettingValueAsync(SettingConsts.WebLogoConsts.WebLogo),
            };
        }

        private async Task<GeneralSettingsEditDto> GetGeneralSettingsAsync()
        {
            var timezone = await SettingManager.GetSettingValueForApplicationAsync(TimingSettingNames.TimeZone);
            var settings = new GeneralSettingsEditDto
            {
                Timezone = timezone,
                TimezoneForComparison = timezone
            };

            var defaultTimeZoneId = await _timeZoneService.GetDefaultTimezoneAsync(SettingScopes.Application, AbpSession.TenantId);
            if (settings.Timezone == defaultTimeZoneId)
            {
                settings.Timezone = string.Empty;
            }

            return settings;
        }

        private async Task<TenantManagementSettingsEditDto> GetTenantManagementSettingsAsync()
        {
            var settings = new TenantManagementSettingsEditDto
            {
                AllowSelfRegistration = await SettingManager.GetSettingValueAsync<bool>(AppSettings.TenantManagement.AllowSelfRegistration),
                IsNewRegisteredTenantActiveByDefault = await SettingManager.GetSettingValueAsync<bool>(AppSettings.TenantManagement.IsNewRegisteredTenantActiveByDefault),
                UseCaptchaOnRegistration = await SettingManager.GetSettingValueAsync<bool>(AppSettings.TenantManagement.UseCaptchaOnRegistration)
            };

            var defaultEditionId = await SettingManager.GetSettingValueAsync(AppSettings.TenantManagement.DefaultEdition);
            if (!string.IsNullOrEmpty(defaultEditionId) && (await _editionManager.FindByIdAsync(Convert.ToInt32(defaultEditionId)) != null))
            {
                settings.DefaultEditionId = Convert.ToInt32(defaultEditionId);
            }

            return settings;
        }

        private async Task<HostUserManagementSettingsEditDto> GetUserManagementAsync()
        {
            return new HostUserManagementSettingsEditDto
            {
                IsEmailConfirmationRequiredForLogin = await SettingManager.GetSettingValueAsync<bool>(AbpZeroSettingNames.UserManagement.IsEmailConfirmationRequiredForLogin),
                SmsVerificationEnabled = await SettingManager.GetSettingValueAsync<bool>(AppSettings.UserManagement.SmsVerificationEnabled),
                IsCookieConsentEnabled = await SettingManager.GetSettingValueAsync<bool>(AppSettings.UserManagement.IsCookieConsentEnabled),
                IsQuickThemeSelectEnabled = await SettingManager.GetSettingValueAsync<bool>(AppSettings.UserManagement.IsQuickThemeSelectEnabled)
            };
        }

        private async Task<EmailSettingsEditDto> GetEmailSettingsAsync()
        {
            var smtpPassword = await SettingManager.GetSettingValueAsync(EmailSettingNames.Smtp.Password);

            return new EmailSettingsEditDto
            {
                DefaultFromAddress = await SettingManager.GetSettingValueAsync(EmailSettingNames.DefaultFromAddress),
                DefaultFromDisplayName = await SettingManager.GetSettingValueAsync(EmailSettingNames.DefaultFromDisplayName),
                SmtpHost = await SettingManager.GetSettingValueAsync(EmailSettingNames.Smtp.Host),
                SmtpPort = await SettingManager.GetSettingValueAsync<int>(EmailSettingNames.Smtp.Port),
                SmtpUserName = await SettingManager.GetSettingValueAsync(EmailSettingNames.Smtp.UserName),
                SmtpPassword = SimpleStringCipher.Instance.Decrypt(smtpPassword),
                SmtpDomain = await SettingManager.GetSettingValueAsync(EmailSettingNames.Smtp.Domain),
                SmtpEnableSsl = await SettingManager.GetSettingValueAsync<bool>(EmailSettingNames.Smtp.EnableSsl),
                SmtpUseDefaultCredentials = await SettingManager.GetSettingValueAsync<bool>(EmailSettingNames.Smtp.UseDefaultCredentials)
            };
        }

        private async Task<SecuritySettingsEditDto> GetSecuritySettingsAsync()
        {
            var passwordComplexitySetting = new PasswordComplexitySetting
            {
                RequireDigit = await SettingManager.GetSettingValueAsync<bool>(AbpZeroSettingNames.UserManagement.PasswordComplexity.RequireDigit),
                RequireLowercase = await SettingManager.GetSettingValueAsync<bool>(AbpZeroSettingNames.UserManagement.PasswordComplexity.RequireLowercase),
                RequireNonAlphanumeric = await SettingManager.GetSettingValueAsync<bool>(AbpZeroSettingNames.UserManagement.PasswordComplexity.RequireNonAlphanumeric),
                RequireUppercase = await SettingManager.GetSettingValueAsync<bool>(AbpZeroSettingNames.UserManagement.PasswordComplexity.RequireUppercase),
                RequiredLength = await SettingManager.GetSettingValueAsync<int>(AbpZeroSettingNames.UserManagement.PasswordComplexity.RequiredLength)
            };

            var defaultPasswordComplexitySetting = new PasswordComplexitySetting
            {
                RequireDigit = Convert.ToBoolean(_settingDefinitionManager.GetSettingDefinition(AbpZeroSettingNames.UserManagement.PasswordComplexity.RequireDigit).DefaultValue),
                RequireLowercase = Convert.ToBoolean(_settingDefinitionManager.GetSettingDefinition(AbpZeroSettingNames.UserManagement.PasswordComplexity.RequireLowercase).DefaultValue),
                RequireNonAlphanumeric = Convert.ToBoolean(_settingDefinitionManager.GetSettingDefinition(AbpZeroSettingNames.UserManagement.PasswordComplexity.RequireNonAlphanumeric).DefaultValue),
                RequireUppercase = Convert.ToBoolean(_settingDefinitionManager.GetSettingDefinition(AbpZeroSettingNames.UserManagement.PasswordComplexity.RequireUppercase).DefaultValue),
                RequiredLength = Convert.ToInt32(_settingDefinitionManager.GetSettingDefinition(AbpZeroSettingNames.UserManagement.PasswordComplexity.RequiredLength).DefaultValue)
            };

            return new SecuritySettingsEditDto
            {
                UseDefaultPasswordComplexitySettings = passwordComplexitySetting.Equals(defaultPasswordComplexitySetting),
                PasswordComplexity = passwordComplexitySetting,
                DefaultPasswordComplexity = defaultPasswordComplexitySetting,
                UserLockOut = await GetUserLockOutSettingsAsync(),
                TwoFactorLogin = await GetTwoFactorLoginSettingsAsync()
            };
        }

        private async Task<HostBillingSettingsEditDto> GetBillingSettingsAsync()
        {
            return new HostBillingSettingsEditDto
            {
                LegalName = await SettingManager.GetSettingValueAsync(AppSettings.HostManagement.BillingLegalName),
                Address = await SettingManager.GetSettingValueAsync(AppSettings.HostManagement.BillingAddress)
            };
        }

        private async Task<OtherSettingsEditDto> GetOtherSettingsAsync()
        {
            return new OtherSettingsEditDto()
            {
                IsQuickThemeSelectEnabled = await SettingManager.GetSettingValueAsync<bool>(AppSettings.UserManagement.IsQuickThemeSelectEnabled)
            };
        }

        private async Task<UserLockOutSettingsEditDto> GetUserLockOutSettingsAsync()
        {
            return new UserLockOutSettingsEditDto
            {
                IsEnabled = await SettingManager.GetSettingValueAsync<bool>(AbpZeroSettingNames.UserManagement.UserLockOut.IsEnabled),
                MaxFailedAccessAttemptsBeforeLockout = await SettingManager.GetSettingValueAsync<int>(AbpZeroSettingNames.UserManagement.UserLockOut.MaxFailedAccessAttemptsBeforeLockout),
                DefaultAccountLockoutSeconds = await SettingManager.GetSettingValueAsync<int>(AbpZeroSettingNames.UserManagement.UserLockOut.DefaultAccountLockoutSeconds)
            };
        }

        private async Task<TwoFactorLoginSettingsEditDto> GetTwoFactorLoginSettingsAsync()
        {
            var twoFactorLoginSettingsEditDto = new TwoFactorLoginSettingsEditDto
            {
                IsEnabled = await SettingManager.GetSettingValueAsync<bool>(AbpZeroSettingNames.UserManagement.TwoFactorLogin.IsEnabled),
                IsEmailProviderEnabled = await SettingManager.GetSettingValueAsync<bool>(AbpZeroSettingNames.UserManagement.TwoFactorLogin.IsEmailProviderEnabled),
                IsSmsProviderEnabled = await SettingManager.GetSettingValueAsync<bool>(AbpZeroSettingNames.UserManagement.TwoFactorLogin.IsSmsProviderEnabled),
                IsRememberBrowserEnabled = await SettingManager.GetSettingValueAsync<bool>(AbpZeroSettingNames.UserManagement.TwoFactorLogin.IsRememberBrowserEnabled),
                IsGoogleAuthenticatorEnabled = await SettingManager.GetSettingValueAsync<bool>(AppSettings.UserManagement.TwoFactorLogin.IsGoogleAuthenticatorEnabled)
            };
            return twoFactorLoginSettingsEditDto;
        }

        #endregion

        #region Update Settings

        public async Task<HostSettingResultDto> UpdateAllSettings(HostSettingsEditDto input)
        {
            var hostSettingResultDto = new HostSettingResultDto();
            var userLoginSetting = await GetUserLoginSettingEditAsync();

            if (userLoginSetting.LoginMethod != input.UserLoginSettingEditDto.LoginMethod &&
                input.UserLoginSettingEditDto.LoginMethod != LoginMethodConsts.Normal)
            {
                hostSettingResultDto.RequiredLogout = true;
            }

            await UpdateGeneralSettingsAsync(input.General);
            await UpdateTenantManagementAsync(input.TenantManagement);
            await UpdateUserManagementSettingsAsync(input.UserManagement);
            await UpdateSecuritySettingsAsync(input.Security);
            await UpdateEmailSettingsAsync(input.Email);
            await UpdateBillingSettingsAsync(input.Billing);
            await UpdateOtherSettingsAsync(input.OtherSettings);
            await UpdateUserLoginSettingsAsync(input.UserLoginSettingEditDto);
            await UpdateCommonSettingEdit(input.CommonSettingEditDto);
            await UpdateLogoCompanySettingAsync(input.LogoCompanySettingDto);
            await UpdateSftpSettingAsync(input.SftpSettingEditDto);

            return hostSettingResultDto;
        }

        private async Task UpdateCommonSettingEdit(CommonSettingEditDto input)
        {
            if (!input.DefaultRecordsCountPerPage.IsNullOrWhiteSpace())
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.WebConsts.DefaultRecordsCountPerPage, input.DefaultRecordsCountPerPage);
            }
            if (!input.PredefinedRecordsCountPerPage.IsNullOrWhiteSpace())
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.WebConsts.PredefinedRecordsCountPerPage, input.PredefinedRecordsCountPerPage);
            }
            if (!input.PhoneNumberRegexValidation.IsNullOrWhiteSpace())
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.WebConsts.PhoneNumberRegexValidation, input.PhoneNumberRegexValidation);
            }
            if (!input.DateTimeFormatClient.IsNullOrWhiteSpace())
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.WebConsts.DateTimeFormatClient, input.DateTimeFormatClient);
            }
            if (!input.DatePickerDisplayFormat.IsNullOrWhiteSpace())
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.WebConsts.DatePickerDisplayFormat, input.DatePickerDisplayFormat);
            }
            if (!input.DatePickerValueFormat.IsNullOrWhiteSpace())
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.WebConsts.DatePickerValueFormat, input.DatePickerValueFormat);
            }
            //luctv: Bo sung Regex Email & Regex ma code & Taxno & FullName
            if (!input.EmailRegexValidation.IsNullOrWhiteSpace())
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.WebConsts.EmailRegexValidation, input.EmailRegexValidation);
            }
            //khangth: Bo sung CoreNoteRegexValidation Dien giai hach toan
            if (!input.CoreNoteRegexValidation.IsNullOrWhiteSpace())
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.WebConsts.CoreNoteRegexValidation, input.CoreNoteRegexValidation);
            }
            // Ma code
            if (!input.CodeNumberRegexValidation.IsNullOrWhiteSpace())
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.WebConsts.CodeNumberRegexValidation, input.CodeNumberRegexValidation);
            }
            // So xe
            if (!input.NumberPlateRegexValidation.IsNullOrWhiteSpace())
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.WebConsts.NumberPlateRegexValidation, input.NumberPlateRegexValidation);
            }
            // So luong toi da
            if (input.MaxQuantityNumber != null)
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.WebConsts.MaxQuantityNumber, input.MaxQuantityNumber.Value.ToString());
            }
            // Ma so thue
            if (!input.TaxNoRegexValidation.IsNullOrWhiteSpace())
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.WebConsts.TaxNoRegexValidation, input.TaxNoRegexValidation);
            }
            //Full Name
            if (!input.FullNameRegexValidation.IsNullOrWhiteSpace())
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.WebConsts.FullNameRegexValidation, input.FullNameRegexValidation);
            }
            // CHieu dai ma code
            if (!input.MaxLenghtRegexValidation.IsNullOrWhiteSpace())
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.WebConsts.MaxLenghtRegexValidation, input.MaxLenghtRegexValidation);
            }
            //End Luctv 15 07 2019
            if (input.LanguageComboboxEnable != null)
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.WebConsts.LanguageComboboxEnable, input.LanguageComboboxEnable.Value.ToString());
            }
            if (input.TimeShowSuccessMessage != null)
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.WebConsts.TimeShowSuccessMessage, input.TimeShowSuccessMessage.Value.ToString());
            }
            if (input.TimeShowWarningMessage != null)
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.WebConsts.TimeShowWarningMessage, input.TimeShowWarningMessage.Value.ToString());
            }
            if (input.TimeShowErrorMessage != null)
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.WebConsts.TimeShowErrorMessage, input.TimeShowErrorMessage.Value.ToString());
            }
            if (input.SearchMenuVisible != null)
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.WebConsts.SearchMenuVisible, input.SearchMenuVisible.Value.ToString());
            }
            if (input.NumberOfFiles != null)
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.WebConsts.NumberOfFiles, input.NumberOfFiles);
            }
            if (input.MaxFilenameLength != null)
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.WebConsts.MaxFilenameLength, input.MaxFilenameLength);
            }
            if (input.FileSizeAttach != null)
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.WebConsts.FileSizeAttach, input.FileSizeAttach.Value.ToString());
            }
            
        }

        private async Task UpdateUserLoginSettingsAsync(UserLoginSettingEditDto input)
        {
            if (!input.AdfsMetadataAddress.IsNullOrWhiteSpace())
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.UserLoginConsts.AdfsMetadataAddress, input.AdfsMetadataAddress);
            }
            if (!input.AdfsWtrealm.IsNullOrWhiteSpace())
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.UserLoginConsts.AdfsWtrealm, input.AdfsWtrealm);
            }
            if (!input.LdapServerName.IsNullOrWhiteSpace())
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.UserLoginConsts.LdapServerName, input.LdapServerName);
            }
            if (!input.LoginMethod.IsNullOrWhiteSpace())
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.UserLoginConsts.LoginMethod, input.LoginMethod);
            }
            if (input.EmailActivationEnable != null)
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.UserLoginConsts.EmailActivationEnable, input.EmailActivationEnable.Value.ToString());
            }
            if (input.FogotPasswordEnable != null)
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.UserLoginConsts.FogotPasswordEnable, input.FogotPasswordEnable.Value.ToString());
            }
        }

        private async Task UpdateSftpSettingAsync(SftpSettingEditDto input)
        {
            if (!input.SFTPURL.IsNullOrWhiteSpace())
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.SFTPFileConsts.SFTPURL, input.SFTPURL);
            }

            if (!input.SFTPUserName.IsNullOrWhiteSpace())
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.SFTPFileConsts.SFTPUserName, input.SFTPUserName);
            }

            if (!input.SFTPPassword.IsNullOrWhiteSpace())
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.SFTPFileConsts.SFTPPassword, input.SFTPPassword);
            }

            if (!input.SFTPTransferMode.IsNullOrWhiteSpace())
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.SFTPFileConsts.SFTPTransferMode, input.SFTPTransferMode);
            }

            if(input.SFTPPortNumber != null)
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.SFTPFileConsts.SFTPPortNumber, input.SFTPPortNumber?.ToString());
            }

            if (input.SFTPSFilePath != null)
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.SFTPFileConsts.SFTPSFilePath, input.SFTPSFilePath?.ToString());
            }
            if (input.SFTPProtocolType != null)
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.SFTPFileConsts.SFTPProtocolType, input.SFTPProtocolType?.ToString());
            }
            //


            if (!input.SFTP2URL.IsNullOrWhiteSpace())
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.SFTPFileConsts.SFTP2URL, input.SFTP2URL);
            }

            if (!input.SFTP2UserName.IsNullOrWhiteSpace())
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.SFTPFileConsts.SFTP2UserName, input.SFTP2UserName);
            }

            if (!input.SFTP2Password.IsNullOrWhiteSpace())
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.SFTPFileConsts.SFTP2Password, input.SFTP2Password);
            }

            if (!input.SFTP2TransferMode.IsNullOrWhiteSpace())
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.SFTPFileConsts.SFTP2TransferMode, input.SFTP2TransferMode);
            }

            if (input.SFTP2PortNumber != null)
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.SFTPFileConsts.SFTP2PortNumber, input.SFTP2PortNumber?.ToString());
            }

            if (input.SFTP2SFilePath != null)
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.SFTPFileConsts.SFTP2SFilePath, input.SFTP2SFilePath?.ToString());
            }


            
            if (input.SFTP2ProtocolType != null)
            {

                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.SFTPFileConsts.SFTP2ProtocolType, input.SFTP2ProtocolType?.ToString());
            }

        }

        private async Task UpdateLogoCompanySettingAsync(LogoCompanySettingDto input)
        {
            if (input.WebLogo != null)
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.WebLogoConsts.WebLogo, input.WebLogo.ToString());
            }
            if (input.LoginLogo != null)
            {
                await SettingManager.ChangeSettingForApplicationAsync(SettingConsts.WebLogoConsts.LogoLogin, input.LoginLogo.ToString());
            }

        }

        private async Task UpdateOtherSettingsAsync(OtherSettingsEditDto input)
        {
            await SettingManager.ChangeSettingForApplicationAsync(
                AppSettings.UserManagement.IsQuickThemeSelectEnabled,
                input.IsQuickThemeSelectEnabled.ToString().ToLowerInvariant()
            );
        }

        private async Task UpdateBillingSettingsAsync(HostBillingSettingsEditDto input)
        {
            await SettingManager.ChangeSettingForApplicationAsync(AppSettings.HostManagement.BillingLegalName, input.LegalName);
            await SettingManager.ChangeSettingForApplicationAsync(AppSettings.HostManagement.BillingAddress, input.Address);

        }

        private async Task UpdateGeneralSettingsAsync(GeneralSettingsEditDto settings)
        {
            if (Clock.SupportsMultipleTimezone)
            {
                if (settings.Timezone.IsNullOrEmpty())
                {
                    var defaultValue = await _timeZoneService.GetDefaultTimezoneAsync(SettingScopes.Application, AbpSession.TenantId);
                    await SettingManager.ChangeSettingForApplicationAsync(TimingSettingNames.TimeZone, defaultValue);
                }
                else
                {
                    await SettingManager.ChangeSettingForApplicationAsync(TimingSettingNames.TimeZone, settings.Timezone);
                }
            }
        }

        private async Task UpdateTenantManagementAsync(TenantManagementSettingsEditDto settings)
        {
            await SettingManager.ChangeSettingForApplicationAsync(
                AppSettings.TenantManagement.AllowSelfRegistration,
                settings.AllowSelfRegistration.ToString().ToLowerInvariant()
            );
            await SettingManager.ChangeSettingForApplicationAsync(
                AppSettings.TenantManagement.IsNewRegisteredTenantActiveByDefault,
                settings.IsNewRegisteredTenantActiveByDefault.ToString().ToLowerInvariant()
            );

            await SettingManager.ChangeSettingForApplicationAsync(
                AppSettings.TenantManagement.UseCaptchaOnRegistration,
                settings.UseCaptchaOnRegistration.ToString().ToLowerInvariant()
            );

            await SettingManager.ChangeSettingForApplicationAsync(
                AppSettings.TenantManagement.DefaultEdition,
                settings.DefaultEditionId?.ToString() ?? ""
            );
        }

        private async Task UpdateUserManagementSettingsAsync(HostUserManagementSettingsEditDto settings)
        {
            await SettingManager.ChangeSettingForApplicationAsync(
                AbpZeroSettingNames.UserManagement.IsEmailConfirmationRequiredForLogin,
                settings.IsEmailConfirmationRequiredForLogin.ToString().ToLowerInvariant()
            );
            await SettingManager.ChangeSettingForApplicationAsync(
                AppSettings.UserManagement.SmsVerificationEnabled,
                settings.SmsVerificationEnabled.ToString().ToLowerInvariant()
            );
            await SettingManager.ChangeSettingForApplicationAsync(
                AppSettings.UserManagement.IsCookieConsentEnabled,
                settings.IsCookieConsentEnabled.ToString().ToLowerInvariant()
            );
        }

        private async Task UpdateSecuritySettingsAsync(SecuritySettingsEditDto settings)
        {
            if (settings.UseDefaultPasswordComplexitySettings)
            {
                await UpdatePasswordComplexitySettingsAsync(settings.DefaultPasswordComplexity);
            }
            else
            {
                await UpdatePasswordComplexitySettingsAsync(settings.PasswordComplexity);
            }

            await UpdateUserLockOutSettingsAsync(settings.UserLockOut);
            await UpdateTwoFactorLoginSettingsAsync(settings.TwoFactorLogin);
        }

        private async Task UpdatePasswordComplexitySettingsAsync(PasswordComplexitySetting settings)
        {

            await SettingManager.ChangeSettingForApplicationAsync(
                AbpZeroSettingNames.UserManagement.PasswordComplexity.RequireDigit,
                settings.RequireDigit.ToString()
            );

            await SettingManager.ChangeSettingForApplicationAsync(
                AbpZeroSettingNames.UserManagement.PasswordComplexity.RequireLowercase,
                settings.RequireLowercase.ToString()
            );

            await SettingManager.ChangeSettingForApplicationAsync(
                AbpZeroSettingNames.UserManagement.PasswordComplexity.RequireNonAlphanumeric,
                settings.RequireNonAlphanumeric.ToString()
            );

            await SettingManager.ChangeSettingForApplicationAsync(
                AbpZeroSettingNames.UserManagement.PasswordComplexity.RequireUppercase,
                settings.RequireUppercase.ToString()
            );

            await SettingManager.ChangeSettingForApplicationAsync(
                AbpZeroSettingNames.UserManagement.PasswordComplexity.RequiredLength,
                settings.RequiredLength.ToString()
            );
        }

        private async Task UpdateUserLockOutSettingsAsync(UserLockOutSettingsEditDto settings)
        {
            await SettingManager.ChangeSettingForApplicationAsync(AbpZeroSettingNames.UserManagement.UserLockOut.IsEnabled, settings.IsEnabled.ToString().ToLowerInvariant());
            await SettingManager.ChangeSettingForApplicationAsync(AbpZeroSettingNames.UserManagement.UserLockOut.DefaultAccountLockoutSeconds, settings.DefaultAccountLockoutSeconds.ToString());
            await SettingManager.ChangeSettingForApplicationAsync(AbpZeroSettingNames.UserManagement.UserLockOut.MaxFailedAccessAttemptsBeforeLockout, settings.MaxFailedAccessAttemptsBeforeLockout.ToString());
        }

        private async Task UpdateTwoFactorLoginSettingsAsync(TwoFactorLoginSettingsEditDto settings)
        {
            await SettingManager.ChangeSettingForApplicationAsync(AbpZeroSettingNames.UserManagement.TwoFactorLogin.IsEnabled, settings.IsEnabled.ToString().ToLowerInvariant());
            await SettingManager.ChangeSettingForApplicationAsync(AbpZeroSettingNames.UserManagement.TwoFactorLogin.IsEmailProviderEnabled, settings.IsEmailProviderEnabled.ToString().ToLowerInvariant());
            await SettingManager.ChangeSettingForApplicationAsync(AbpZeroSettingNames.UserManagement.TwoFactorLogin.IsSmsProviderEnabled, settings.IsSmsProviderEnabled.ToString().ToLowerInvariant());
            await SettingManager.ChangeSettingForApplicationAsync(AppSettings.UserManagement.TwoFactorLogin.IsGoogleAuthenticatorEnabled, settings.IsGoogleAuthenticatorEnabled.ToString().ToLowerInvariant());
            await SettingManager.ChangeSettingForApplicationAsync(AbpZeroSettingNames.UserManagement.TwoFactorLogin.IsRememberBrowserEnabled, settings.IsRememberBrowserEnabled.ToString().ToLowerInvariant());
        }

        private async Task UpdateEmailSettingsAsync(EmailSettingsEditDto settings)
        {
            await SettingManager.ChangeSettingForApplicationAsync(EmailSettingNames.DefaultFromAddress, settings.DefaultFromAddress);
            await SettingManager.ChangeSettingForApplicationAsync(EmailSettingNames.DefaultFromDisplayName, settings.DefaultFromDisplayName);
            await SettingManager.ChangeSettingForApplicationAsync(EmailSettingNames.Smtp.Host, settings.SmtpHost);
            await SettingManager.ChangeSettingForApplicationAsync(EmailSettingNames.Smtp.Port, settings.SmtpPort.ToString(CultureInfo.InvariantCulture));
            await SettingManager.ChangeSettingForApplicationAsync(EmailSettingNames.Smtp.UserName, settings.SmtpUserName);
            await SettingManager.ChangeSettingForApplicationAsync(EmailSettingNames.Smtp.Password, SimpleStringCipher.Instance.Encrypt(settings.SmtpPassword));
            await SettingManager.ChangeSettingForApplicationAsync(EmailSettingNames.Smtp.Domain, settings.SmtpDomain);
            await SettingManager.ChangeSettingForApplicationAsync(EmailSettingNames.Smtp.EnableSsl, settings.SmtpEnableSsl.ToString().ToLowerInvariant());
            await SettingManager.ChangeSettingForApplicationAsync(EmailSettingNames.Smtp.UseDefaultCredentials, settings.SmtpUseDefaultCredentials.ToString().ToLowerInvariant());
        }

        #endregion
    }
}