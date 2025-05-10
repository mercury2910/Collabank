using Abp.Application.Services.Dto;
using Common.gAMSPro.TlUsers;
using Common.gAMSPro.TlUsers.Dto;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Common.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]
    public class TlUserController : CoreAmsProControllerBase
    {
        private readonly ITlUserAppService tlUserAppService;

        public TlUserController(ITlUserAppService tlUserAppService)
        {
            this.tlUserAppService = tlUserAppService;
        }

        [HttpPost]
        public async Task<PagedResultDto<TL_USER_ENTITY>> TL_USER_Search([FromBody]TL_USER_ENTITY input)
        {
            return await tlUserAppService.TL_USER_Search(input);
        }

        [HttpPost]
        public async Task<PagedResultDto<TL_USER_ENTITY>> TLUSER_MANAGER_SEARCH([FromBody] TL_USER_ENTITY input)
        {
            return await tlUserAppService.TLUSER_MANAGER_SEARCH(input);
        }

        [HttpPost]
        public async Task<IDictionary<string,object>> TL_USER_Ins([FromBody]TL_USER_ENTITY input)
        {
            return await tlUserAppService.TL_USER_Ins(input);
        }

        [HttpPost]
        public async Task<IDictionary<string, object>> TL_USER_Upd([FromBody]TL_USER_ENTITY input)
        {
            return await tlUserAppService.TL_USER_Upd(input);
        }

        [HttpGet]
        public async Task<TL_USER_ENTITY> TL_USER_ById(string id)
        {
            return await tlUserAppService.TL_USER_ById(id);
        }

        [HttpDelete]
        public async Task<IDictionary<string, object>> TL_USER_Del(string id)
        {
            return await tlUserAppService.TL_USER_Del(id);
        }

        [HttpPost]
        public async Task<IDictionary<string, object>> TL_USER_App(string id, string currentUserName)
        {
            return await tlUserAppService.TL_USER_App(id, currentUserName);
        }

        [HttpPost]
        public async Task<PagedResultDto<TL_USER_ENTITY>> TL_USER_REPORT_SEARCH([FromBody] TL_USER_ENTITY input)
        {
            return await tlUserAppService.TL_USER_REPORT_SEARCH(input);
        }
    }
}
