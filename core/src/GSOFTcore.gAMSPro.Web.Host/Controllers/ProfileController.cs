using Abp.AspNetCore.Mvc.Authorization;
using GSOFTcore.gAMSPro.Storage;

namespace GSOFTcore.gAMSPro.Web.Controllers
{
    [AbpMvcAuthorize]
    public class ProfileController : ProfileControllerBase
    {
        public ProfileController(ITempFileCacheManager tempFileCacheManager) :
            base(tempFileCacheManager)
        {
        }
    }

}