using GSOFTcore.gAMSPro.Dto;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace GSOFTcore.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]
    public class ImageController : gAMSProControllerBase
    {
        [HttpPost]
        public FileUploadDto UploadImageFile([FromBody]FileUploadDto image)
        {
            const string directImage = "/IMAGE_IMPORT/";
            var bytes = Convert.FromBase64String(image.BASE64);
            using (var imageFile = new FileStream("./wwwroot" + directImage + image.FILE_NAME, FileMode.Create))
            {
                imageFile.Write(bytes, 0, bytes.Length);
                imageFile.Flush();
                image.URL = directImage + image.FILE_NAME;
                return image;
            }

        }
    }
}
