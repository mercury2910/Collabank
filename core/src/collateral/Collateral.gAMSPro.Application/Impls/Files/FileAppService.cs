using Abp.Authorization;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Files
{
    [AbpAuthorize]
    public class FileAppService : gAMSProCollateralAppServiceBase, IFileAppService
    {
        private readonly ICloudinaryService _cloudinaryService;

        public FileAppService(ICloudinaryService cloudinaryService)
        {
            _cloudinaryService = cloudinaryService;
        }

        public async Task<List<string>> UploadImages(List<IFormFile> files)
        {
            var result = await _cloudinaryService.UploadImages(files);
            return result.Select(x => x.PublicId).ToList();
        }

        public async Task<List<string>> UploadFiles(List<IFormFile> files)
        {
            var result = await _cloudinaryService.UploadFiles(files);
            return result.Select(x => x.PublicId).ToList();
        }

        public Task<List<string>> GetImages(List<string> publicIds)
        {
            return _cloudinaryService.GetImages(publicIds);
        }

        public Task<List<string>> GetFiles(List<string> publicIds)
        {
            return _cloudinaryService.GetFiles(publicIds);
        }

    }
}
