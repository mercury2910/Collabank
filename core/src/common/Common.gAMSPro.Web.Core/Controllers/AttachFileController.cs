using Abp.AspNetZeroCore.Net;
using Abp.Auditing;
using Abp.UI;
using Common.gAMSPro.Configuration;
using Common.gAMSPro.Intfs.AttachFiles;
using Common.gAMSPro.Intfs.AttachFiles.Dto;
using Common.gAMSPro.Intfs.Utilities;
using Core.gAMSPro.CoreModule.Utils;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Core;
using GSOFTcore.gAMSPro.Dto;
using GSOFTcore.gAMSPro.Storage;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using NUglify.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Common.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]
    public class AttachFileController : CoreAmsProControllerBase
    {
        IAttachFileAppService attachFileAppService;
        readonly IUltilityAppService ultilityAppService;
        private readonly IFilesFtpHelper filesFtpHelper;
        private readonly IConfigurationRoot appConfiguration;
        private readonly ITempFileCacheManager _tempFileCacheManager;

        private readonly string directionImport;

        public AttachFileController(ITempFileCacheManager _tempFileCacheManager, IAttachFileAppService attachFileAppService, IHostingEnvironment env, IUltilityAppService ultilityAppService, IFilesFtpHelper filesFtpHelper)
        {
            this.attachFileAppService = attachFileAppService;
            this.ultilityAppService = ultilityAppService;
			this.filesFtpHelper = filesFtpHelper;
            appConfiguration = env.GetAppConfiguration();
            directionImport = appConfiguration["App:ImportImageRootAddress"];
            this._tempFileCacheManager = _tempFileCacheManager;

        }

        [HttpPost]
        public async Task<List<CM_ATTACH_FILE_ENTITY>> CM_ATTACH_FILE_By_RefMaster(string refMaster)
        {
            return await attachFileAppService.CM_ATTACH_FILE_By_RefMaster(refMaster);
        }

        [HttpPost]
        public async Task<List<CM_ATTACH_FILE_MODEL>> CM_ATTACH_FILE_By_RefId(string[] refIds)
        {
            return await attachFileAppService.CM_ATTACH_FILE_By_RefId(refIds);
        }

        [HttpPost]
        public async Task<InsertResult> CM_ATTACH_FILE_Ins([FromBody]CM_ATTACH_FILE_INPUT attachFileModel)
        {
            return await attachFileAppService.CM_ATTACH_FILE_Ins_New(attachFileModel);
        }

        [HttpPost]
        public async Task<InsertResult> CM_ATTACH_FILE_Upd([FromBody]CM_ATTACH_FILE_INPUT attachFileModel)
        {
            return await attachFileAppService.CM_ATTACH_FILE_Upd_New(attachFileModel);
        }

        [HttpPost]
        public async Task<CM_ATTACH_FILE_ENTITY> TestFile()
        {
            return null;
        }

        [HttpPost]
        public async Task<CM_ATTACH_FILE_INPUT> MoveTmpFile([FromBody]CM_ATTACH_FILE_INPUT input)
        {
            return await ultilityAppService.MoveTmpFile(input);
        }

        [HttpPost]
        public IActionResult Delete_g_path(string g)
        {
            if (!ultilityAppService.Delete_g_path(g))
            {
                return Forbid();
            }
            return Ok();
        }

        //[HttpPost]
        //public IActionResult DeleteMultTmpFile(string[] tmpFiles)
        //{
        //    foreach (var tmpFilePath in tmpFiles)
        //    {
        //        if (!ultilityAppService.DeleteTmpFile(tmpFilePath))
        //        {
        //            continue;
        //        }
        //    }
        //    return Ok();
        //}

        //[HttpPost]
        //public async Task<InsertResult> UploadImageFiles([FromBody]List<CM_IMAGE_ENTITY> images, string refId, string folderName)
        //{
        //    try
        //    {
        //        string directImage = "./IMAGE_IMPORT/";
        //        //if (!Directory.Exists("./wwwroot/IMAGE_IMPORT"))
        //        //{
        //        //    System.IO.Directory.CreateDirectory("./wwwroot/IMAGE_IMPORT");

        //        //}
        //        //if (!Directory.Exists("./wwwroot/IMAGE_IMPORT/" + folderName))
        //        //{
        //        //    System.IO.Directory.CreateDirectory("./wwwroot/IMAGE_IMPORT/" + folderName);

        //        //}
        //        if (!Directory.Exists("./IMAGE_IMPORT"))
        //        {
        //            Directory.CreateDirectory("./IMAGE_IMPORT");
        //        }
        //        //System.IO.Directory.CreateDirectory("./wwwroot/IMAGE_IMPORT/" + folderName);
        //        images.ForEach(async image =>
        //        {
        //            if (image.PATH == null)
        //            {
        //                //Remove header
        //                image.BASE64 = image.BASE64.Substring(image.BASE64.IndexOf(",") + 1);

        //                var bytes = Convert.FromBase64String(image.BASE64);
        //                using (var imageFile = new FileStream(directImage + image.FILE_NAME, FileMode.Create))
        //                {
        //                    imageFile.Write(bytes, 0, bytes.Length);
        //                    imageFile.Flush();
        //                    image.PATH = "/" + folderName + "/" + image.FILE_NAME;
        //                }
        //                await filesFtpHelper.UploadImage_Server3(image.FILE_NAME, folderName);
        //            }
        //        });
        //        return await attachFileAppService.CM_IMAGE_Ins(images, refId);
        //    }
        //    catch (Exception e)
        //    {
        //        throw new UserFriendlyException(message: e.Message);
        //    }

        //}

        private bool checkFileImage(string s)
        {
            s = s.ToUpper();
            if (s.Contains(".JPG") || s.Contains(".JPEG") || s.Contains(".JPE") || s.Contains(".BMP") || s.Contains(".GIF") || s.Contains(".PNG"))
                return true;
            return false;
        }
        private bool checkFileOffice(string s)
        {
            s = s.ToUpper();
            if (s.Contains(".DO") || s.Contains(".PD") || s.Contains(".PPT") || s.Contains("XLS"))
                return true;
            return false;
        }
        [HttpPost]
        public async Task<InsertResult> UploadImageFiles([FromBody]List<CM_IMAGE_ENTITY> images, string refId, string folderName)
        {
            try
            {
                //string directImage = "./wwwroot/IMAGE_IMPORT/";
                //if (!Directory.Exists("./wwwroot/IMAGE_IMPORT"))
                //{
                //    System.IO.Directory.CreateDirectory("./wwwroot/IMAGE_IMPORT");

                //}
                //if (!Directory.Exists("./wwwroot/IMAGE_IMPORT/" + folderName))
                //{
                //    System.IO.Directory.CreateDirectory("./wwwroot/IMAGE_IMPORT/" + folderName);

                //}
                //if (!Directory.Exists("./wwwroot/IMAGE_IMPORT"))
                //{
                //    Directory.CreateDirectory("./wwwroot/IMAGE_IMPORT");
                //}
                // TIENLEE 04-06-2022 Vá lỗi Directory Traversal
                Boolean check = false;
                foreach (var file in images)
                {
                    if (checkFileImage(file.FILE_NAME))
                    {
                        check = true;
                    }
                    else
                    {
                        check = false;
                        break;
                    }
                }
                if (!check)
                {
                    throw new UserFriendlyException(message: "File denied.");
                }
                foreach (var file in images)
                {
                    if (file.PATH != "")
                    {
                        file.PATH = "/" + file.PATH.Replace(@"/", @"").Replace(@".", @"");
                    }
                }

                if (!Directory.Exists(directionImport + "\\" + folderName))
                {
                    Directory.CreateDirectory(directionImport + "\\" + folderName);
                }
                images.ForEach(async image =>
                {
                    if (image.PATH == null && image.BASE64 != null)
                    {

                        using (var imageFile = new FileStream(directionImport + "\\" + folderName + "\\" + image.FILE_NAME, FileMode.Create))
                        {
                            image.BASE64 = image.BASE64.Substring(image.BASE64.IndexOf(",") + 1);

                            var bytes = Convert.FromBase64String(image.BASE64);

                            imageFile.Write(bytes, 0, bytes.Length);
                            imageFile.Flush();
                            image.PATH = "\\" + folderName + "\\" + image.FILE_NAME;
                        }


                        //await filesFtpHelper.UploadImage_Server3(image.FILE_NAME, folderName);
                    }
                });
                return await attachFileAppService.CM_IMAGE_Ins(images, refId);
            }
            catch (Exception e)
            {
                throw new UserFriendlyException(message: e.Message);
            }

        }


        [HttpGet]
        public async Task<List<CM_IMAGE_ENTITY>> CM_IMAGE_ByRefId(string ref_id)
        {
            return await attachFileAppService.CM_IMAGE_ByRefId(ref_id);
        }

        [HttpGet]
        public async Task<List<CM_IMAGE_ENTITY>> CM_IMAGE_ByAssCode(string ass_code)
        {
            return await attachFileAppService.CM_IMAGE_ByAssCode(ass_code);
        }

        [HttpGet]
        public async Task<List<CM_IMAGE_ENTITY>> CM_IMAGE_GetNearAsset(string assId, DateTime? INVENTORY_DT)
        {
            return await attachFileAppService.CM_IMAGE_GetNearAsset(assId, INVENTORY_DT);
        }

        [HttpGet]
        public async Task<List<CM_IMAGE_ENTITY>> CM_IMAGE_GetFirstAsset(string assId, DateTime? INVENTORY_DT)
        {
            return await attachFileAppService.CM_IMAGE_GetFirstAsset(assId, INVENTORY_DT);
        }
        [HttpGet]

        public FileDto GetImage(string image_path, string image_name)
        {
            // TIENLEE 04-06-2022 Vá lỗi Directory Traversal
            if (image_path != "")
            {
                image_path = "/" + image_path.Replace(@"/..", @"").Replace(@".", @"").Replace(@"..", @"/").Replace(@"//", @"/");
            }
            try
            {
                var reportByteArray = System.IO.File.ReadAllBytes(image_path);

                //var reportByteArray = GetByteFromUrl(image_path);
                FileDto file = new FileDto();

                var fileName = image_path.Substring(image_path.LastIndexOf("/") + 1);


                file = new FileDto(string.IsNullOrEmpty(image_name) ? fileName : image_name, MimeTypeNames.ImageJpeg);
                _tempFileCacheManager.SetFile(file.FileToken, reportByteArray);

                return file;

            }
            catch (Exception e)
            {
                throw new UserFriendlyException(message: e.Message);
            }
        }
        private byte[] GetByteFromUrl(string path)
        {
            // TIENLEE 04-06-2022 Vá lỗi Directory Traversal
            if (path != "")
            {
                path = "/" + path.Replace(@"/..", @"").Replace(@".", @"").Replace(@"..", @"/").Replace(@"//", @"/");
            }
            try
            {
                using (var webClient = new WebClient())
                {
                    byte[] imageBytes = webClient.DownloadData(path);
                    return imageBytes;
                }

            }
            catch (Exception e)
            {
                throw new UserFriendlyException(message: e.Message);
            }
        }
    }
}
