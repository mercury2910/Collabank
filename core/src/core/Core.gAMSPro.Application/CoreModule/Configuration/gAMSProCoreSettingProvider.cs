using Abp.Configuration;
using Core.gAMSPro.Consts;
using Core.gAMSPro.CoreModule.Consts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Linq;

namespace Core.gAMSPro.Configuration
{
    public class gAMSProCoreSettingProvider : SettingProvider
    {
        private readonly IConfigurationRoot _appConfiguration;

        public gAMSProCoreSettingProvider(IHostingEnvironment env)
        {
            _appConfiguration = env.GetAppConfiguration();
        }

        public override IEnumerable<SettingDefinition> GetSettingDefinitions(SettingDefinitionProviderContext context)
        {
            return GetGAMSProCoreSettings()
                .Union(GetUserLoginSettings())
                .Union(GetLogoCompanySettings())
                .Union(GetSFtpSettings());
        }

        private IEnumerable<SettingDefinition> GetGAMSProCoreSettings()
        {
            return new[] {
                new SettingDefinition(SettingConsts.WebConsts.DefaultRecordsCountPerPage, "10", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.WebConsts.IsResponsive, "True", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.WebConsts.PredefinedRecordsCountPerPage, "[5, 10, 25, 50, 100, 250, 500, 1000]", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.WebConsts.ResizableColumns, "True", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.WebConsts.PhoneNumberRegexValidation, @"^[0-9\-\+]{9,15}$", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.WebConsts.DateTimeFormatClient, @"YYYY-MM-DDTHH:mm:ss+07:00", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.WebConsts.DatePickerDisplayFormat, @"d/m/Y", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.WebConsts.DatePickerValueFormat, @"Y/m/d", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.WebConsts.LanguageComboboxEnable, "True", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.WebConsts.TimeShowSuccessMessage, "3000", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.WebConsts.TimeShowWarningMessage, "3000", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.WebConsts.TimeShowErrorMessage, "0", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.WebConsts.EmailRegexValidation, @"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.WebConsts.CodeNumberRegexValidation, @"", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.WebConsts.NumberPlateRegexValidation, @"^[a-zA-Z0-9\s-.]{1,}$", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.WebConsts.TaxNoRegexValidation, @"^[0-9a-zA-Z-,( ),(,),-,.]{0,34}$", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.WebConsts.FullNameRegexValidation, @"^[0-9a-zA-Z-,( ),(,),-,.]{0,34}$", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.WebConsts.MaxLenghtRegexValidation, "15", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.WebConsts.SearchMenuVisible, "True", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.WebConsts.MaxQuantityNumber, "1000000", scopes: SettingScopes.Application, isVisibleToClients: true),
                // khai bao them 2 regex kich thuoc file & phan mo rong cua file
                  new SettingDefinition(SettingConsts.WebConsts.FileSizeAttach, "10", scopes: SettingScopes.Application, isVisibleToClients: false),
                new SettingDefinition(SettingConsts.WebConsts.NumberOfFiles, "10", scopes: SettingScopes.Application, isVisibleToClients: false),
                new SettingDefinition(SettingConsts.WebConsts.MaxFilenameLength, "30", scopes: SettingScopes.Application, isVisibleToClients: true),              
                new SettingDefinition(SettingConsts.WebConsts.FileExtensionAttach, "txt,doc,docx,xls,xlsx,pdf,jpg,png,rar,zip", scopes: SettingScopes.Application, isVisibleToClients: false),
                new SettingDefinition(SettingConsts.WebConsts.DateReportDisplayFormat, "DD/MM/YYYY", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.WebConsts.CoreNoteRegexValidation, @"^[A-Za-z0-9.\-,\s]{1,}$", scopes: SettingScopes.Application, isVisibleToClients: true),
            };
        }

        private IEnumerable<SettingDefinition> GetUserLoginSettings()
        {
            return new[] {
                new SettingDefinition(SettingConsts.UserLoginConsts.LoginMethod, LoginMethodConsts.Normal, scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.UserLoginConsts.LdapServerName, "ldapserver", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.UserLoginConsts.AdfsWtrealm, "Wtrealm", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.UserLoginConsts.AdfsMetadataAddress, "MetadataAddress", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.UserLoginConsts.EmailActivationEnable, "True", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.UserLoginConsts.FogotPasswordEnable, "True", scopes: SettingScopes.Application, isVisibleToClients: true)
            };
        }

        private IEnumerable<SettingDefinition> GetSFtpSettings()
        {
            return new[] {
                new SettingDefinition(SettingConsts.SFTPFileConsts.SFTPURL, "CB6Q9RaECk95X+8e/bZLMw==", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.SFTPFileConsts.SFTPUserName, "MNmpbhbO3pM=", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.SFTPFileConsts.SFTPPassword, "MxuyjfVnx4o=", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.SFTPFileConsts.SFTPTransferMode, "Ascii", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.SFTPFileConsts.SFTPPortNumber, "22", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.SFTPFileConsts.SFTPSFilePath, "TSdWDovBF48=", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.SFTPFileConsts.SFTPProtocolType, "FTP", scopes: SettingScopes.Application, isVisibleToClients: true),

                new SettingDefinition(SettingConsts.SFTPFileConsts.SFTP2URL, "CB6Q9RaECk95X+8e/bZLMw==", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.SFTPFileConsts.SFTP2UserName, "MNmpbhbO3pM=", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.SFTPFileConsts.SFTP2Password, "MxuyjfVnx4o=", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.SFTPFileConsts.SFTP2TransferMode, "Ascii", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.SFTPFileConsts.SFTP2PortNumber, "22", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.SFTPFileConsts.SFTP2SFilePath, "TSdWDovBF48=", scopes: SettingScopes.Application, isVisibleToClients: true),
                 new SettingDefinition(SettingConsts.SFTPFileConsts.SFTP2ProtocolType, "FTP", scopes: SettingScopes.Application, isVisibleToClients: true),
            };
        }

        private IEnumerable<SettingDefinition> GetLogoCompanySettings()
        {
            return new[] {
                new SettingDefinition(SettingConsts.WebLogoConsts.WebLogo, "/logo/web_logo.png", scopes: SettingScopes.Application, isVisibleToClients: true),
                new SettingDefinition(SettingConsts.WebLogoConsts.LogoLogin, "/logo/web_logo_login.png", scopes: SettingScopes.Application, isVisibleToClients: true),
            };
        }
    }
}
