using Abp.Authorization;
using Abp.Extensions;
using Abp.UI;
using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using Common.gAMSPro.Configuration;
using Common.gAMSPro.Intfs.RoxyFilemans.Dto;
using Common.gAMSPro.Intfs.Utilities;
using Core.gAMSPro;
using Core.gAMSPro.CoreModule.Utils;
using GSOFTcore.gAMSPro.Authorization;
using GSOFTcore.gAMSPro.Authorization.Users.Profile.Dto;
using GSOFTcore.gAMSPro.Storage;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Common.gAMSPro.Impls.Utilities
{
    [AbpAuthorize]
    public class UltilityAppService : gAMSProCoreAppServiceBase, IUltilityAppService
    {
        private readonly string _tmpFilePath;
        private readonly string _filePath;
        private readonly string _systemRootPath;
        private readonly string _access_id;
        private readonly string _access_secret_key;
        private readonly string _bucket_name;
        private readonly IConfigurationRoot _appConfiguration;
        private readonly IBinaryObjectManager binaryObjectManager;
        private readonly TempFileCacheManager tempFileCacheManager;
        private readonly IAmazonS3 _awsS3Client;
        public UltilityAppService(IHostingEnvironment env,
            IBinaryObjectManager binaryObjectManager,
            TempFileCacheManager tempFileCacheManager)
        {
            _appConfiguration = env.GetAppConfiguration();
            _tmpFilePath = _appConfiguration["App:FileUploadTempPath"];
            _filePath = _appConfiguration["App:FileUploadPath"];
            _systemRootPath = env.ContentRootPath;
            this.tempFileCacheManager = tempFileCacheManager;
            this.binaryObjectManager = binaryObjectManager;
            _access_id = _appConfiguration["UploadS3:accessId"];
            _access_secret_key = _appConfiguration["UploadS3:accessSecretKey"];
            _bucket_name = _appConfiguration["UploadS3:BucketName"];
            _awsS3Client = new AmazonS3Client(_access_id, _access_secret_key, RegionEndpoint.APSoutheast1);
        }
        public async Task<bool> IsApproveFunction(string functionId)
        {
            return await base.IsApproveFunct(null, functionId);
        }

        public string GetProcedureContent(string procedureName)
        {
            return storeProcedureProvider.GetProcedureContent(procedureName);
        }

        string GetPhysicPath(string filePath)
        {
            if (!filePath.StartsWith(_tmpFilePath))
            {
                filePath = _tmpFilePath + filePath;
            }
            return _systemRootPath + "/wwwroot" + _tmpFilePath + filePath.Substring(_tmpFilePath.Length);
        }

        //public bool DeleteTmpFile(string tmpFilePath)
        //{
        //    var userName = GetCurrentUserName();
        //    if (!tmpFilePath.StartsWith(_filePath + "/" + userName))
        //    {
        //        return false;
        //    }
        //    tmpFilePath = GetPhysicPath(tmpFilePath);
        //    if (File.Exists(tmpFilePath))
        //    {
        //        System.IO.File.Delete(tmpFilePath);
        //    }
        //    return true;
        //}



        /// <summary>
        /// Moved Physics Path
        /// </summary>
        /// <param name="tmpFilePath"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        string MoveFile(string tmpFilePath, string userName)
        {
            var oldFile = GetPhysicPath(tmpFilePath);
            if (!tmpFilePath.StartsWith(_tmpFilePath + "/" + userName) && !File.Exists(oldFile))
            {
                return null;
            }
            var fileInfo = new FileInfo(oldFile);
            var destination = _systemRootPath + "/wwwroot" + tmpFilePath.Replace(_tmpFilePath, _filePath);
            destination = destination.Replace("/", "\\");

            var destinationPathAndName = SplitPathAndName(destination);
            var folderDestination = destinationPathAndName[0];

            if (File.Exists(destination))
            {
                var fileName = destinationPathAndName[1];
                var fileNameAndEtx = SplitFilenameAndEtx(fileName);

                var name = fileNameAndEtx[0];

                var indexOf_ = name.LastIndexOf("_");
                fileName = name.Substring(0, indexOf_) + "_" + Guid.NewGuid() + "." + fileNameAndEtx[1];

                destination = folderDestination + "/" + fileName;
            }

            if (!Directory.Exists(folderDestination))
            {
                Directory.CreateDirectory(folderDestination);
            }
            fileInfo.CopyTo(destination, true);
            byte[] file = File.ReadAllBytes(oldFile);

            Stream stream = new MemoryStream(file);
            //FileStream fileStream = fileInfo.Create();  
            var status = this.UploadFileToS3(stream, fileInfo.Name);
            Console.WriteLine(status);
            File.Delete(destination);
            return destination.Replace(_systemRootPath + "/wwwroot", "");
        }
        public bool IsFileExistsS3(string fileName, string versionId, string bucketName)
        {
            try
            {
                GetObjectMetadataRequest request = new GetObjectMetadataRequest()
                {
                    BucketName = bucketName,
                    Key = fileName,
                    VersionId = !string.IsNullOrEmpty(versionId) ? versionId : null
                };
                var response = _awsS3Client.GetObjectMetadataAsync(request).Result;

                return true;
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException is AmazonS3Exception awsEx)
                {
                    if (string.Equals(awsEx.ErrorCode, "NoSuchBucket"))
                        return false;

                    else if (string.Equals(awsEx.ErrorCode, "NotFound"))
                        return false;
                }

                throw;
            }
        }
        public async Task<bool> DeleteFileS3Async(string bucketName, string key)
        {
            try
            {
                var bucketExists = await _awsS3Client.DoesS3BucketExistAsync(bucketName);
                if (bucketExists)
                {
                    // await _s3Client.DeleteObjectAsync(bucketName, key);
                    var status = await _awsS3Client.DeleteObjectAsync(bucketName, key);
                    if (status.HttpStatusCode == HttpStatusCode.OK)
                        return true;
                    else
                        return false;
                }
                return false;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<byte[]> DownloadFileAsyncS3(string file, string bucketName)
        {
            MemoryStream ms = null;

            try
            {
                GetObjectRequest getObjectRequest = new GetObjectRequest
                {
                    BucketName = bucketName,
                    Key = file
                };
                using (var response = await _awsS3Client.GetObjectAsync(getObjectRequest))
                {
                    if (response.HttpStatusCode == HttpStatusCode.OK)
                    {
                        using (ms = new MemoryStream())
                        {
                            await response.ResponseStream.CopyToAsync(ms);
                        }
                    }
                }

                if (ms is null || ms.ToArray().Length < 1)
                    throw new FileNotFoundException(string.Format("The document '{0}' is not found", file));

                return ms.ToArray();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task UploadFileToS3(Stream file, string namefile)
        {
            using (var client = new AmazonS3Client(_access_id, _access_secret_key, RegionEndpoint.APSoutheast1))
            {

                var uploadRequest = new TransferUtilityUploadRequest
                {
                    InputStream = file,
                    Key = namefile,
                    BucketName = _bucket_name,
                    CannedACL = S3CannedACL.PublicRead
                };

                var fileTransferUtility = new TransferUtility(client);
                await fileTransferUtility.UploadAsync(uploadRequest);
            }
        }
        public async Task<CM_ATTACH_FILE_INPUT> MoveTmpFile(CM_ATTACH_FILE_INPUT input)
        //bool MoveTmpFile(string[] tmpFiles)
        {
            // delete file old
            if (input.OldFiles != null && input.OldFiles.Length > 0)
            {
                var filesNeedDel = input.OldFiles.Where(x => !input.NewFiles.Contains(x) && !input.NewFiles.Contains(x.Replace(_filePath, _tmpFilePath)));
                foreach (var file in filesNeedDel)
                {
                    var key = file.Substring(file.LastIndexOf("/") + 1);
                    var status = await this.DeleteFileS3Async(_bucket_name, key);
                    var filePath = _systemRootPath + "/wwwroot/" + file;
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                    }
                }
            }

            var result = new CM_ATTACH_FILE_INPUT();
            result.Ids = input.Ids;

            var physicsPath = new List<string>();
            var userName = GetCurrentUserName();

            List<string> filePhysics = new List<string>();

            // move master
            if (input.AttachFile != null)
            {
                result.AttachFile = new CM_ATTACH_FILE_ENTITY();
                result.AttachFile.TYPE = input.AttachFile.TYPE;
                result.AttachFile.ATTACH_ID = input.AttachFile.ATTACH_ID;
                result.AttachFile.ATTACH_DT = input.AttachFile.ATTACH_DT;
                result.AttachFile.INDEX = input.AttachFile.INDEX;
                filePhysics = GetFilesPhysics(input.AttachFile);
                result.AttachFile.FILE_NAME_OLD = input.AttachFile.FILE_NAME_OLD;
                foreach (var file in filePhysics)
                {
                    string newFile = "";
                    if (file.StartsWith(_filePath) || ("/" + file).StartsWith(_filePath))
                    {
                        newFile = _systemRootPath + "/wwwroot" + file;
                    }
                    else
                    {
                        newFile = MoveFile(file, userName);
                    }
                    if (newFile.IsNullOrWhiteSpace())
                    {
                        continue;
                    }
                    var pathAndName = SplitPathAndName(newFile);
                    result.AttachFile.PATH_NEW += "|" + pathAndName[0].Substring((_systemRootPath + "/wwwroot").Length);
                    result.AttachFile.FILE_NAME_NEW += "|" + pathAndName[1];
                }
                if (result.AttachFile.PATH_NEW != null && result.AttachFile.PATH_NEW.Length > 1)
                {
                    result.AttachFile.PATH_NEW = result.AttachFile.PATH_NEW.Substring(1);
                }
                if (result.AttachFile.FILE_NAME_NEW != null && result.AttachFile.FILE_NAME_NEW.Length > 1)
                {
                    result.AttachFile.FILE_NAME_NEW = result.AttachFile.FILE_NAME_NEW.Substring(1);
                }
            }



            // move detail
            if (input.Childs != null)
            {
                result.Childs = new List<CM_ATTACH_FILE_ENTITY>();
                foreach (var detail in input.Childs)
                {
                    if (detail == null)
                    {
                        continue;
                    }

                    filePhysics = GetFilesPhysics(detail);
                    detail.PATH_NEW = "";
                    detail.FILE_NAME_NEW = "";
                    foreach (var file in filePhysics)
                    {
                        string newFile = "";
                        if (file.StartsWith(_filePath) || ("/" + file).StartsWith(_filePath))
                        {
                            newFile = _systemRootPath + "/wwwroot" + file;
                        }
                        else
                        {
                            newFile = MoveFile(file, userName);
                        }
                        if (newFile.IsNullOrWhiteSpace())
                        {
                            continue;
                        }
                        var pathAndName = SplitPathAndName(newFile);
                        detail.PATH_NEW += "|" + pathAndName[0].Substring((_systemRootPath + "/wwwroot").Length);
                        detail.FILE_NAME_NEW += "|" + pathAndName[1];
                    }

                    if (detail.PATH_NEW != null && detail.PATH_NEW.Length > 1)
                    {
                        detail.PATH_NEW = detail.PATH_NEW.Substring(1);
                    }
                    if (detail.FILE_NAME_NEW != null && detail.FILE_NAME_NEW.Length > 1)
                    {
                        detail.FILE_NAME_NEW = detail.FILE_NAME_NEW.Substring(1);
                    }
                    result.Childs.Add(detail);
                }
            }


            //var paths = (input.AttachFile?.PATH_NEW ?? "").Split("|").ToList();
            //var fileNames = (input.AttachFile?.FILE_NAME_NEW ?? "").Split("|").ToList();
            //if (input.Childs != null)
            //{
            //    foreach (var child in input.Childs)
            //    {
            //        paths.AddRange((child?.PATH_NEW ?? "").Split("|"));
            //        fileNames.AddRange((child?.FILE_NAME_NEW ?? "").Split("|"));
            //    }
            //}

            //if (paths.Count != fileNames.Count)
            //{
            //    return null;
            //}

            //var tmpFiles = new List<string>();
            //for (var i = 0; i < paths.Count; i++)
            //{
            //    tmpFiles.Add(paths[i] + "/" + fileNames[i]);
            //}


            // move file master



            //foreach (var tmpFilePath in tmpFiles)
            //{
            //    var oldFile = GetPhysicPath(tmpFilePath);
            //    if (!tmpFilePath.StartsWith(_filePath + "/" + userName) || !File.Exists(oldFile))
            //    {
            //        continue;
            //    }
            //    var fileInfo = new FileInfo(oldFile);
            //    var destination = _systemRootPath + "/wwwroot" + tmpFilePath;
            //    destination = destination.Replace("/", "\\");
            //    var folderDestination = destination.Substring(0, destination.LastIndexOf("\\"));
            //    if (!Directory.Exists(folderDestination))
            //    {
            //        Directory.CreateDirectory(folderDestination);
            //    }
            //    fileInfo.CopyTo(destination, true);
            //    File.Delete(oldFile);
            //}
            return result;
        }

        private bool checkFileImage(string s)
        {
            s = s.ToUpper();
            string[] spearator = { ",", " " };
            String[] strlist = _appConfiguration["HostFix:AllowImages"].Split(spearator, StringSplitOptions.RemoveEmptyEntries);

            foreach (var c in strlist)
            {
                if (s.Contains(c))
                    return true;
            }

            return false;
        }
        private bool checkFileOffice(string s)
        {
            s = s.ToUpper();
            string[] spearator = { ",", " " };
            String[] strlist = _appConfiguration["HostFix:AllowFiles"].Split(spearator, StringSplitOptions.RemoveEmptyEntries);

            foreach (var c in strlist)
            {
                if (s.Contains(c))
                    return true;
            }

            return false;
        }
        
        private string slipUrl(string url)
        {
            return url.Replace(@"./", @"").Replace(@"..", @"").Replace(@"//", @"/").Replace(@"etc","");
        }

        private string replaceFileName(string name)
        {
            string[] spearator = { "/", " " };
            String[] strlist = name.Split(spearator, StringSplitOptions.RemoveEmptyEntries);
            string lastString = "";
            foreach (var c in strlist)
            {
                lastString = c;
            }
            return lastString.Replace("..","");
        }

        [AbpAuthorize(AppPermissions.Pages_Administration_Host_Settings)]
        public async Task<UPLOAD_W_T_RESULT> UploadFile(string d, string fileName, string g, IFormFileCollection files, ISession session, bool isAjaxUpload, string settingName)
        {
            // TIENLEE 04-06-2022 Vá lỗi Directory Traversal
            if (d != "/logo")
            {
                return new UPLOAD_W_T_RESULT()
                {
                    Result = SuccessCode.Error,
                    Message = "File denied."
                };
                //throw new UserFriendlyException(message: "Url denied.");
            }
            Boolean check = false;
            foreach (var file in files)
            {
                if (checkFileImage(file.FileName) || checkFileOffice(file.FileName))
                {
                    if (checkFileImage(fileName) || checkFileOffice(fileName))
                    {
                        check = true;
                    }
                }
                else
                {
                    check = false;
                    break;
                }
            }
            if (!check)
            {
                return new UPLOAD_W_T_RESULT()
                {
                    Result = SuccessCode.Error,
                    Message = "File denied."
                };
                //throw new UserFriendlyException(message: "Url denied.");
            }
            try
            {
                if (g.IsNullOrWhiteSpace())
                {
                    g = Guid.NewGuid().ToString();
                }

                if (!fileName.IsNullOrEmpty())
                {
                    fileName = slipUrl(fileName);
                    fileName = replaceFileName(fileName);
                }
                var dir = _systemRootPath + "/wwwroot" + d;
                d = dir;

                //_systemRootPath + "/wwwroot/logo/../inetpub/wwwroot/wwwroot/Reports/COMMON/BC_USER.xlsx;
                if (!Directory.Exists(d))
                {
                    Directory.CreateDirectory(d);
                }
                bool hasErrors = false;
                CM_ATTACH_FILE_ENTITY attachFile = new CM_ATTACH_FILE_ENTITY();

                string dest = "";
                try
                {
                    foreach (Microsoft.AspNetCore.Http.IFormFile file in files)
                    {
                        FileInfo f = new FileInfo(file.FileName);
                        dest = Path.Combine(d, fileName);

                        var i = dest.IndexOf("?v=");
                        if (i >= 0)
                        {
                            dest = dest.Substring(0, i);
                        }

                        using (FileStream saveFile = new FileStream(dest, FileMode.Create))
                        {
                            FileInfo fdInfo = new FileInfo(dest);
                            await LogFile(fdInfo.FullName, FileLogAction.UploadFile, fdInfo.Length, fdInfo.Extension);
                            file.CopyTo(saveFile);
                        }

                        //TIENLEE 28-06-2022
                        var value = await SettingManager.GetSettingValueAsync(settingName);
                        string nameFile = ""; //string lastValue = ""; 
                        if (value != null)
                        {
                            //value = value.Substring(value.IndexOf(".")+1, value.Length);
                            i = value.IndexOf("?v=");
                            if (i >= 0)
                            {
                                value = value.Substring(0, i).Replace(@"/..", @"").Replace(@"..", @"/").Replace(@"//", @"/");
                                //lastValue = value.Substring(0, value.LastIndexOf("/"));
                            }

                            if (settingName == "gAMSProCore.WebLogo") nameFile = "web_logo";
                            else nameFile = "web_logo_login";
                            value = "/logo/" + nameFile + "." + files[0].ContentType.Substring(6, files[0].ContentType.Length - 6) + "?v=" + Guid.NewGuid().ToString();
                            await SettingManager.ChangeSettingForApplicationAsync(settingName, value);
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                if (isAjaxUpload)
                {
                    if (hasErrors)
                    {
                        return new UPLOAD_W_T_RESULT()
                        {
                            Result = SuccessCode.Error,
                            Message = "Error",
                            CM_ATTACH_FILE_ENTITY = null
                        };
                    }
                }

                return new UPLOAD_W_T_RESULT()
                {
                    Result = SuccessCode.Success,
                    Message = "UpdateLoad File Success!",
                    CM_ATTACH_FILE_ENTITY = attachFile
                };
            }
            catch (Exception ex)
            {
                var res = ex.Message;
                if (ex.Message.Contains("Could not find a part of the path")) res = "Could not find a part of the path.";
                return new UPLOAD_W_T_RESULT()
                {
                    Result = SuccessCode.Error,
                    Message = res,
                    CM_ATTACH_FILE_ENTITY = null
                };
            }
        }
        
        [AbpAuthorize(AppPermissions.Pages_Administration_Host_Settings)]
        public async Task UploadLogo(UpdateProfilePictureInput input)
        {
            byte[] byteArray;

            var imageBytes = tempFileCacheManager.GetFile(input.FileToken);

            if (imageBytes == null)
            {
                throw new UserFriendlyException("There is no such image file with the token: " + input.FileToken);
            }

            using (var bmpImage = new Bitmap(new MemoryStream(imageBytes)))
            {
                using (var stream = new MemoryStream())
                {
                    bmpImage.Save(stream, bmpImage.RawFormat);
                    byteArray = stream.ToArray();
                }
            }

            //if (byteArray.Length > MaxProfilPictureBytes)
            //{
            //    throw new UserFriendlyException(L("ResizedProfilePicture_Warn_SizeLimit", AppConsts.ResizedMaxProfilPictureBytesUserFriendlyValue));
            //}

            var storedFile = new BinaryObject(AbpSession.TenantId, byteArray);
            await binaryObjectManager.SaveAsync(storedFile);
        }

        public bool Delete_g_path(string g)
        {
            // TIENLEE 04-06-2022 Vá lỗi Directory Traversal
            if (g != "")
            {
                g = "/" + g.Replace(@"/", @"").Replace(@".", @"").Replace(@"..", @"/").Replace(@"//", @"/");
            }
            var d = _systemRootPath + "/wwwroot" + _tmpFilePath + "/" + g;
            if (Directory.Exists(d))
            {
                Directory.Delete(d, true);
            }
            return true;
        }

        public bool DEL_FILE(string[] files)
        {
            foreach (var file in files)
            {
                if (("/" + file).StartsWith(_filePath))
                {
                    //    File.Delete(_systemRootPath + "/wwwroot/" + file);
                }
            }

            return true;
        }
    }
}