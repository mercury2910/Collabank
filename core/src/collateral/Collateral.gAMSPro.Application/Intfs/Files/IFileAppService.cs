using Abp.Application.Services;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Files
{
    public interface IFileAppService : IApplicationService
    {
        Task<List<string>> UploadImages(List<IFormFile> files);
        Task<List<string>> UploadFiles(List<IFormFile> files);
        Task<List<string>> GetImages(List<string> publicIds);
        Task<List<string>> GetFiles(List<string> publicIds);
    }
}