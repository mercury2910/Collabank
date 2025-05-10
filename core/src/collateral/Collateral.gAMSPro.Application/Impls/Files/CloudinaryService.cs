using Abp;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Http;
using Serilog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Files
{
    public class CloudinaryService : gAMSProCollateralAppServiceBase, ICloudinaryService
    {
        private readonly Cloudinary _cloudinary;
        public CloudinaryService(Cloudinary cloudinary)
        {
            _cloudinary = cloudinary;
        }

        public async Task<List<ImageUploadResult>> UploadImages(List<IFormFile> files)
        {
            var uploadResults = new List<ImageUploadResult>();
            foreach (var file in files)
            {
                if (file == null || file.Length == 0)
                {
                    throw new AbpException("No file uploaded.");
                }
                using var stream = new MemoryStream();
                await file.CopyToAsync(stream);
                stream.Position = 0; // Reset the position of the stream to 0 before reading from it

                var uploadParams = new ImageUploadParams()
                {
                    File = new FileDescription(file.FileName, stream),
                };
                try
                {
                    var uploadResult = _cloudinary.Upload(uploadParams);
                    if (uploadResult.Error != null)
                    {
                        throw new AbpException(uploadResult.Error.Message);
                    }
                    uploadResults.Add(uploadResult);
                }
                catch (Exception ex)
                {
                    Log.Error($"An error occurred while uploading the files: {ex.Message}");
                    throw;
                }
            }
            return uploadResults;
        }


        public async Task<List<RawUploadResult>> UploadFiles(List<IFormFile> files)
        {
            var uploadResults = new List<RawUploadResult>();
            foreach (var file in files)
            {
                if (file == null || file.Length == 0)
                {
                    throw new AbpException("No file uploaded.");
                }
                using var stream = new MemoryStream();
                await file.CopyToAsync(stream);
                stream.Position = 0; // Reset the position of the stream to 0 before reading from it

                var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(file.FileName);
                var fileExtension = Path.GetExtension(file.FileName);

                var uploadParams = new RawUploadParams()
                {
                    File = new FileDescription(file.FileName, stream)
                };
                try
                {
                    var uploadResult = _cloudinary.Upload(uploadParams);
                    if (uploadResult.Error != null)
                    {
                        throw new AbpException(uploadResult.Error.Message);
                    }
                    uploadResults.Add(uploadResult);
                }
                catch (Exception ex)
                {
                    Log.Error($"An error occurred while uploading the files: {ex.Message}");
                    throw;
                }
            }
            return uploadResults;
        }

        public async Task<List<string>> GetImages(List<string> publicIds)
        {
            var tasks = publicIds.Select(publicId => Task.Run(() =>
            {
                try
                {
                    var url = _cloudinary.Api.UrlImgUp
                        .Secure(true)
                        .Transform(new Transformation().Quality("auto").FetchFormat("auto"))
                        .BuildUrl(publicId);

                    return url;
                }
                catch (Exception ex)
                {
                    // Log the error message here
                    Log.Error($"An error occurred while getting the images: {ex.Message}");
                    throw;
                }
            }));

            var urls = await Task.WhenAll(tasks);
            return urls.Where(url => url != null).ToList();
        }

        public async Task<List<string>> GetFiles(List<string> publicIds)
        {
            var tasks = publicIds.Select(publicId => Task.Run(() =>
            {
                try
                {
                    var encodedPublicId = System.Net.WebUtility.UrlEncode(publicId);
                    var url = _cloudinary.Api.Url
                        .Secure(true)
                        .ResourceType("raw")
                        .BuildUrl(encodedPublicId);

                    url = url.Insert(url.LastIndexOf('/') + 1, "upload/");

                    return url;
                }
                catch (Exception ex)
                {
                    // Log the error message here
                    Log.Error($"An error occurred while getting the raw files: {ex.Message}");
                    throw;
                }
            }));

            var urls = await Task.WhenAll(tasks);
            return urls.Where(url => url != null).ToList();
        }
    }
}
