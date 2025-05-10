using Abp.Application.Services;
using Common.gAMSPro.Intfs.RoxyFilemans.Dto;
using Core.gAMSPro.CoreModule.Utils;
using GSOFTcore.gAMSPro.Authorization.Users.Profile.Dto;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace Common.gAMSPro.Intfs.Utilities
{
    public interface IUltilityAppService : IApplicationService
    {
        Task<bool> IsApproveFunction(string functionId);
        string GetProcedureContent(string procedureName);
        //bool DeleteTmpFile(string tmpFilePath);
        Task<CM_ATTACH_FILE_INPUT> MoveTmpFile(CM_ATTACH_FILE_INPUT input);
        bool Delete_g_path(string g);
        bool DEL_FILE(string[] files);
        Task<UPLOAD_W_T_RESULT> UploadFile(string d, string fileName, string g, IFormFileCollection files, ISession session, bool isAjaxUpload, string settingName);
        Task UploadLogo(UpdateProfilePictureInput input);
        Task<byte[]> DownloadFileAsyncS3(string file, string bucketName);
    }
}
