using Collateral.gAMSPro.Files;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]

    public class FileController : CollateralControllerBase
    {
        private readonly IFileAppService _fileAppService;
        public FileController(IFileAppService fileAppService)
        {
            _fileAppService = fileAppService;
        }

        [HttpPost]
        public Task<List<string>> UploadImages(List<IFormFile> files)
        {
            return _fileAppService.UploadImages(files);
        }

        [HttpPost]
        public Task<List<string>> UploadFiles(List<IFormFile> files)
        {
            return _fileAppService.UploadFiles(files);
        }

        [HttpGet]
        public Task<List<string>> GetImages(List<string> publicIds)
        {
            return _fileAppService.GetImages(publicIds); 
        }

        [HttpGet]
        public Task<List<string>> GetFiles(List<string> publicIds)
        {
            return _fileAppService.GetFiles(publicIds);
        }
    }
}
