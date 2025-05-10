using Abp.Application.Services;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Files
{
    public interface ICloudinaryService : IApplicationService
    {
        Task<List<ImageUploadResult>> UploadImages(List<IFormFile> files);
        Task<List<RawUploadResult>> UploadFiles(List<IFormFile> files);
        Task<List<string>> GetImages(List<string> publicIds);
        Task<List<string>> GetFiles(List<string> publicIds);
    }
}