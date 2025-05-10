namespace GSOFTcore.gAMSPro.Configuration.Host.Dto
{
    public class UserLoginSettingEditDto
    {
        public string LoginMethod { get; set; }
        public string LdapServerName { get; set; }
        public string AdfsWtrealm { get; set; }
        public string AdfsMetadataAddress { get; set; }
        public bool? EmailActivationEnable { get; set; }
        public bool? FogotPasswordEnable { get; set; }
    }

    public class SftpSettingEditDto
    {
        public string SFTPURL { get; set; }
        public string SFTPUserName { get; set; }
        public string SFTPPassword { get; set; }
        public string SFTPTransferMode { get; set; }
        public string SFTPPortNumber { get; set; }
        public string SFTPSFilePath { get; set; }
        public string SFTPProtocolType { get; set; }

        public string SFTP2URL { get; set; }
        public string SFTP2UserName { get; set; }
        public string SFTP2Password { get; set; }
        public string SFTP2TransferMode { get; set; }
        public string SFTP2PortNumber { get; set; }
        public string SFTP2SFilePath { get; set; }

        public string SFTP2ProtocolType { get; set; }
    }
}