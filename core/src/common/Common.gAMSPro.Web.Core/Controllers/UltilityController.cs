using Abp.Configuration;
using Common.gAMSPro.Intfs.RoxyFilemans.Dto;
using Common.gAMSPro.Intfs.Utilities;
using GSOFTcore.gAMSPro.Core;
using GSOFTcore.gAMSPro.Dto;
using GSOFTcore.gAMSPro.Storage;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Common.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]
    public class UltilityController : CoreAmsProControllerBase
    {
        readonly IUltilityAppService ultilityAppService;
        readonly ITempFileCacheManager tempFileCacheManager;

        ISettingManager settingManager;
        readonly IFilesFtpHelper filesFtpHelper;


        public UltilityController(IUltilityAppService ultilityAppService, ITempFileCacheManager tempFileCacheManager, ISettingManager settingManager, IFilesFtpHelper filesFtpHelper)
        {
            this.ultilityAppService = ultilityAppService;
            this.tempFileCacheManager = tempFileCacheManager;
            this.settingManager = settingManager;
            this.filesFtpHelper = filesFtpHelper;
        }

        [HttpGet]
        public async Task<bool> IsApproveFunct(string functionId)
        {
            return await ultilityAppService.IsApproveFunction(functionId);
        }

        [HttpGet]
        public IActionResult GetProcedureContent(string procedureName)
        {
            return Content(ultilityAppService.GetProcedureContent(procedureName), "text/plain");
        }

        [HttpGet]
        public async Task<string> GetLogFile()
        {
            return System.IO.File.ReadAllText(Directory.GetCurrentDirectory() + "/App_Data/Logs/Logs.txt");
        }

        //[HttpPost]
        //public IActionResult DeleteTmpFile(string tmpFilePath)
        //{
        //    if(!ultilityAppService.DeleteTmpFile(tmpFilePath))
        //    {
        //        return Forbid();
        //    }
        //    return Ok();
        //}


        /*[HttpGet]
        public  FileDto DownloadFile(string path)
        {
            try
            {
                //Get File name
                string fileName = path.Substring(path.LastIndexOf('/') + 1, path.Length - path.LastIndexOf('/') - 1);
                //Read file
                var bytet=  ultilityAppService.DownloadFileAsyncS3(fileName, "uploadfile-collabank");
                using (await)
                {

                }
                if (bytet.IsCompleted)
                {
                    Console.WriteLine(bytet);
                }
                    
                byte[] bytes = System.IO.File.ReadAllBytes("wwwroot/" + path);

                //Get mime Type
                string contentType;
                new FileExtensionContentTypeProvider().TryGetContentType(fileName, out contentType);

                FileDto file = new FileDto(fileName, contentType ?? "application/octet-stream");
                tempFileCacheManager.SetFile(file.FileToken, bytes);
                return  file;
                
            }
            catch (Exception e)
            {
                throw e;
            }

        }*/
        [HttpGet]
        public async Task<FileDto> DownloadFile(string path)
        {
            try
            {
                //Get File name
                string fileName = path.Substring(path.LastIndexOf('/') + 1, path.Length - path.LastIndexOf('/') - 1);
                //Read file
                var bytes = await ultilityAppService.DownloadFileAsyncS3(fileName, "uploadfile-collabank");
               
                //byte[] bytes = System.IO.File.ReadAllBytes("wwwroot/" + path);

                //Get mime Type
                string contentType;
                new FileExtensionContentTypeProvider().TryGetContentType(fileName, out contentType);

                FileDto file = new FileDto(fileName, contentType ?? "application/octet-stream");
                tempFileCacheManager.SetFile(file.FileToken, bytes);
                return file;

            }
            catch (Exception e)
            {
                throw e;
            }

        }
        [HttpPost]
        public bool DEL_F(string[] files)
        {
            return ultilityAppService.DEL_FILE(files);
        }


        [HttpPost]
        public async Task<UPLOAD_W_T_RESULT> UploadLogo(string d, string fileName, string g, string settingName)
        {
            var files = HttpContext.Request.Form.Files;
            var session = HttpContext.Session;

            return await ultilityAppService.UploadFile(d, fileName, g, files, session, true, settingName);
        }

        [HttpGet]
        public async Task UploadSFtp(string content, string _fileName)
        {
            var sftpResult = await filesFtpHelper.UploadContent_Server1(_fileName, content);
        }

    }
}
