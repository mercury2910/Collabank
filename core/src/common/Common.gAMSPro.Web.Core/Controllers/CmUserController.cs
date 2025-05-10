using Abp.Application.Services.Dto;
using Common.gAMSPro.Divisions;
using Common.gAMSPro.Divisions.Dto;
using Common.gAMSPro.Intfs.Users;
using Common.gAMSPro.Intfs.Users.Dto;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Common.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]
    public class CmUserController : CoreAmsProControllerBase
    {
        private readonly ICmUserAppService cmUserAppService;

        public CmUserController(ICmUserAppService cmUserAppService)
        {
            this.cmUserAppService = cmUserAppService;
        }

        [HttpPost]
        public async Task<PagedResultDto<TLUSER_GETBY_BRANCHID_ENTITY>> TLUSER_GETBY_BRANCHID([FromBody]TLUSER_GETBY_BRANCHID_ENTITY tlUserFilter)
        {
            return await cmUserAppService.TLUSER_GETBY_BRANCHID(tlUserFilter);
        }
        
    }
}
