using Abp.Authorization;
using Abp.Configuration;
using gAMS_Collabank.Web.Services;
using GSOFTcore.gAMSPro.Authorization;
using System;
using System.Configuration;
using System.IO;
using System.Threading.Tasks;
using WinSCP;

namespace GSOFTcore.gAMSPro.Core
{
    public interface IFilesFtpHelper
    {
        Task<bool> UploadContent_Server1(string fileName, string content);
        Task<bool> UploadContent_Server2(string fileName, string content);

        Task<bool> UploadContent_Server1_T(string fileName, MemoryStream data );
        Task<bool> UploadContent_Server2_T(string fileName, MemoryStream data);
    }
    public class FilesFtpHelper : IFilesFtpHelper
    {
        public FilesFtpHelper(ISettingManager settingManager)
        {
            this.settingManager = settingManager;
        }

        ISettingManager settingManager;

        public void Download()
        {
            try
            {
                string ftpurl = ConfigurationManager.AppSettings["FTPUrl"];
                string ftpusername = ConfigurationManager.AppSettings["FTPUsername"];
                string ftppassword = ConfigurationManager.AppSettings["FTPPassword"];
                string ftpSSHFingerPrint = ConfigurationManager.AppSettings["SSHFingerPrint"];

                string ftpfilepath = ConfigurationManager.AppSettings["FtpFilePath"];
                string Download = ConfigurationManager.AppSettings["Download"];

                SessionOptions sessionOptions = new SessionOptions
                {
                    Protocol = Protocol.Sftp,
                    HostName = ftpurl,
                    UserName = ftpusername,
                    Password = ftppassword,
                    PortNumber = 22,
                    SshHostKeyFingerprint = ftpSSHFingerPrint
                };

                using (Session session = new Session())
                {
                    session.SessionLogPath = "";
                    session.Open(sessionOptions);
                    RemoteDirectoryInfo directory = session.ListDirectory("/Export/");
                    foreach (RemoteFileInfo fileInfo in directory.Files)
                    {
                        TransferOptions transferOptions = new TransferOptions();
                        transferOptions.TransferMode = TransferMode.Binary;
                        transferOptions.FilePermissions = null;
                        transferOptions.PreserveTimestamp = false;
                        transferOptions.ResumeSupport.State = TransferResumeSupportState.Off;
                        TransferOperationResult transferResult;
                        transferResult = session.GetFiles("/Export/" + fileInfo.Name, Download, false, transferOptions);
                        transferResult.Check();
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }
        [AbpAuthorize(AppPermissions.Pages_Administration_Host_Settings)]

        public async Task<bool> UploadContent_Server1(string fileName, string content)
        {
            var sftpPath = Directory.GetCurrentDirectory() + "\\FileSftpTemp\\";

            if(!Directory.Exists(sftpPath))
            {
                Directory.CreateDirectory(sftpPath);
            }

            sftpPath += Guid.NewGuid().ToString() + ".txt";

            File.WriteAllText(sftpPath, content);

            string ftpurl = await settingManager.GetSettingValueAsync("gAMSProCore.SFTPURL");
            string ftpusername = await settingManager.GetSettingValueAsync("gAMSProCore.SFTPUserName");
            string ftppassword = await settingManager.GetSettingValueAsync("gAMSProCore.SFTPPassword");
            string ftpfilepath = await settingManager.GetSettingValueAsync("gAMSProCore.SFTPSFilePath");
            string portNumber = await settingManager.GetSettingValueAsync("gAMSProCore.SFTPPortNumber");
			string fileTransferMode = await settingManager.GetSettingValueAsync("gAMSProCore.SFTPTransferMode");
            string ProtocolType = await settingManager.GetSettingValueAsync("gAMSProCore.SFTPProtocolType");


            return UploadFile(sftpPath, fileName, ftpurl, ftpusername, ftppassword, ftpfilepath, portNumber, fileTransferMode, ProtocolType);
        }

        public async Task<bool> UploadContent_Server2(string fileName, string content)
        {
            var sftpPath = Directory.GetCurrentDirectory() + "\\FileSftpTemp\\";

            if (!Directory.Exists(sftpPath))
            {
                Directory.CreateDirectory(sftpPath);
            }

            sftpPath += Guid.NewGuid().ToString() + ".txt";

            File.WriteAllText(sftpPath, content);

            string ftpurl = await settingManager.GetSettingValueAsync("gAMSProCore.SFTP2URL");
            string ftpusername = await settingManager.GetSettingValueAsync("gAMSProCore.SFTP2UserName");
            string ftppassword = await settingManager.GetSettingValueAsync("gAMSProCore.SFTP2Password");
            string ftpfilepath = await settingManager.GetSettingValueAsync("gAMSProCore.SFTP2SFilePath");
            string portNumber = await settingManager.GetSettingValueAsync("gAMSProCore.SFTP2PortNumber");
			string fileTransferMode = await settingManager.GetSettingValueAsync("gAMSProCore.SFTP2TransferMode");
            string ProtocolType = await settingManager.GetSettingValueAsync("gAMSProCore.SFTP2ProtocolType");


            return UploadFile(sftpPath, fileName, ftpurl, ftpusername, ftppassword, ftpfilepath, portNumber, fileTransferMode, ProtocolType);
        }



        public bool UploadFile(string sourcefilepath, string nameOfFile, string ftpurl, string ftpusername,string ftppassword, string ftpfilepath, string portNumber, string fileTransferMode, string ProtocolType)
        {
            bool success = false;
            try
            {
                string filename = Path.GetFileName(sourcefilepath);


                ftpurl = EncryptDataGS.DeEncryptTwoWay(ftpurl);
                ftpusername = EncryptDataGS.DeEncryptTwoWay(ftpusername);
                ftppassword = EncryptDataGS.DeEncryptTwoWay(ftppassword);
                ftpfilepath = EncryptDataGS.DeEncryptTwoWay(ftpfilepath) + "/" + nameOfFile;

				//string sshHostKeyFingerPrint = "ssh-rsa 1024 8f:0d:6f:ad:a6:c5:53:ff:c2:66:5a:1a:32:dd:28:59";

				int pn = 0;
				try
				{
					pn = int.Parse(portNumber);
				}
				catch
				{

				}

                SessionOptions sessionOptions = new SessionOptions
                {
                    Protocol = ProtocolType == "Sftp" ? Protocol.Sftp : Protocol.Ftp,
                    HostName = ftpurl,
                    UserName = ftpusername,
                    Password = ftppassword,
                    PortNumber = pn,
                    TimeoutInMilliseconds = 300000,
                    
					//,SshHostKeyFingerprint = sshHostKeyFingerPrint
				};

                if(ProtocolType== "Sftp")
				    sessionOptions.GiveUpSecurityAndAcceptAnySshHostKey = true;


				using (Session session = new Session())
                {
                    // Connect
                    session.Open(sessionOptions);

                    // Upload files
                    TransferOptions transferOptions = new TransferOptions();
					if(fileTransferMode == "Ascii")
					{
						transferOptions.TransferMode = TransferMode.Ascii;
					}
					else
					{
						transferOptions.TransferMode = TransferMode.Binary;
					}

					TransferOperationResult transferResult = session.PutFiles(sourcefilepath, ftpfilepath, false, transferOptions);

					// Throw on any error
					//transferResult.Check();

					// Print results
					//foreach (TransferEventArgs transfer in transferResult.Transfers)
					//{
					//    success = true;
					//}

					// Delete the file after uploading
					//if (File.Exists(sourcefilepath))
					//{
					//	File.Delete(sourcefilepath);
					//}
					return transferResult.IsSuccess;
				}


			}
			catch (Exception ex)
            {
                throw ex;
            }
            return success;
        }

        public async Task<bool> UploadContent_Server1_T(string fileName, MemoryStream data)
        {
            var sftpPath = Directory.GetCurrentDirectory() + "\\FileSftpTemp\\";

            if (!Directory.Exists(sftpPath))
            {
                Directory.CreateDirectory(sftpPath);
            }

            sftpPath +=  fileName.ToString() + ".xlsx";

            File.WriteAllBytes(sftpPath,data.GetBuffer());


            
            string ftpurl = await settingManager.GetSettingValueAsync("gAMSProCore.SFTPURL");
            string ftpusername = await settingManager.GetSettingValueAsync("gAMSProCore.SFTPUserName");
            string ftppassword = await settingManager.GetSettingValueAsync("gAMSProCore.SFTPPassword");
            string ftpfilepath = await settingManager.GetSettingValueAsync("gAMSProCore.SFTPSFilePath");
            string portNumber = await settingManager.GetSettingValueAsync("gAMSProCore.SFTPPortNumber");
            string fileTransferMode = await settingManager.GetSettingValueAsync("gAMSProCore.SFTPTransferMode");
            string ProtocolType = await settingManager.GetSettingValueAsync("gAMSProCore.SFTPProtocolType");


            return UploadFile(sftpPath, fileName.ToString() + ".xlsx", ftpurl, ftpusername, ftppassword, ftpfilepath, portNumber, fileTransferMode, ProtocolType);
        }

        public async Task<bool> UploadContent_Server2_T(string fileName, MemoryStream data)
        {
            var sftpPath = Directory.GetCurrentDirectory() + "\\FileSftpTemp\\";

            if (!Directory.Exists(sftpPath))
            {
                Directory.CreateDirectory(sftpPath);
            }

            sftpPath += fileName.ToString() + ".xlsx";

            File.WriteAllBytes(sftpPath, data.GetBuffer());

            string ftpurl = await settingManager.GetSettingValueAsync("gAMSProCore.SFTP2URL");
            string ftpusername = await settingManager.GetSettingValueAsync("gAMSProCore.SFTP2UserName");
            string ftppassword = await settingManager.GetSettingValueAsync("gAMSProCore.SFTP2Password");
            string ftpfilepath = await settingManager.GetSettingValueAsync("gAMSProCore.SFTP2SFilePath");
            string portNumber = await settingManager.GetSettingValueAsync("gAMSProCore.SFTP2PortNumber");
            string fileTransferMode = await settingManager.GetSettingValueAsync("gAMSProCore.SFTP2TransferMode");
            string ProtocolType = await settingManager.GetSettingValueAsync("gAMSProCore.SFTP2ProtocolType");


            return UploadFile(sftpPath, fileName.ToString() + ".xlsx", ftpurl, ftpusername, ftppassword, ftpfilepath, portNumber, fileTransferMode, ProtocolType);
        }

    }
}
