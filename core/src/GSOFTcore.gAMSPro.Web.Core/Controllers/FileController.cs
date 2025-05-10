using Abp.Auditing;
using GSOFTcore.gAMSPro.Dto;
using GSOFTcore.gAMSPro.Storage;
using Microsoft.AspNetCore.Mvc;
using SautinSoft;
using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Web.Controllers
{
    public class FileController : gAMSProControllerBase
    {
        private readonly ITempFileCacheManager _tempFileCacheManager;
        private readonly IBinaryObjectManager _binaryObjectManager;

        public FileController(
            ITempFileCacheManager tempFileCacheManager,
            IBinaryObjectManager binaryObjectManager
        )
        {
            _tempFileCacheManager = tempFileCacheManager;
            _binaryObjectManager = binaryObjectManager;
        }

        [DisableAuditing]
        public ActionResult PreviewPdfFile(FileDto file)
        {
            var fileBytes = _tempFileCacheManager.GetFile(file.FileToken);
            if (fileBytes == null)
            {
                return NotFound(L("RequestedFileDoesNotExists"));
            }

            return new FileContentResult(fileBytes, "application/pdf");
        }

        [DisableAuditing]
        public ActionResult PreviewExcelFile(FileDto file)
        {
            var fileBytes = _tempFileCacheManager.GetFile(file.FileToken);
            if (fileBytes == null)
            {
                return NotFound(L("RequestedFileDoesNotExists"));
            }


            ExcelToPdf x = new ExcelToPdf();

            // Set PDF as output format.
            x.OutputFormat = SautinSoft.ExcelToPdf.eOutputFormat.Pdf;


            byte[] pdfBytes = null;

            pdfBytes = x.ConvertBytes(fileBytes);


            return new FileContentResult(pdfBytes, "application/pdf");
        }

        [DisableAuditing]
        public ActionResult DownloadTempFile(FileDto file)
        {
            var fileBytes = _tempFileCacheManager.GetFile(file.FileToken);
            if (fileBytes == null)
            {
                return NotFound(L("RequestedFileDoesNotExists"));
            }

			var cd = new System.Net.Mime.ContentDisposition
			{
				FileName = file.FileName,
				Inline = true,
			};

			Response.Headers.Add("Content-Disposition", cd.ToString());

			return File(fileBytes, file.FileType, file.FileName);
        }

        [DisableAuditing]
        public async Task<ActionResult> DownloadBinaryFile(Guid id, string contentType, string fileName)
        {
            var fileObject = await _binaryObjectManager.GetOrNullAsync(id);
            if (fileObject == null)
            {
                return StatusCode((int)HttpStatusCode.NotFound);
            }

            return File(fileObject.Bytes, contentType, fileName);
        }
       
    }
}