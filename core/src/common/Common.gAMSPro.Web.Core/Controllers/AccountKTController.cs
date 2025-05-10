using Common.gAMSPro.Intfs.AccountKT;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text;
using Common.gAMSPro.Intfs.AccountKT.Dto;
using Abp.Application.Services.Dto;

namespace Common.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]
    public class AccountKTController : CoreAmsProControllerBase
    {
        private readonly IAccountKTAppService _accountKTAppService;

        public AccountKTController (IAccountKTAppService accountKTAppService)
        {
            this._accountKTAppService = accountKTAppService;
        }

        [HttpPost]
        public async Task<IDictionary<string, object>> CM_ACCOUNT_KT_Ins([FromBody] CM_ACCOUNT_KT_ENTITY input)
        {
            return await _accountKTAppService.CM_ACCOUNT_KT_Ins(input);
        }

        [HttpPost]
        public async Task<IDictionary<string, object>> CM_ACCOUNT_KT_Upd([FromBody] CM_ACCOUNT_KT_ENTITY input)
        {
            return await _accountKTAppService.CM_ACCOUNT_KT_Upd(input);
        }

        [HttpPost]
        public async Task<IDictionary<string, object>> CM_ACCOUNT_KT_Del(string id)
        {
            return await _accountKTAppService.CM_ACCOUNT_KT_Del(id);
        }

        [HttpPost]
        public async Task<IDictionary<string, object>> CM_ACCOUNT_KT_Appr(string id, string currentUserName)
        {
            return await _accountKTAppService.CM_ACCOUNT_KT_Appr(id, currentUserName);
        }

        [HttpPost]
        public async Task<PagedResultDto<CM_ACCOUNT_KT_ENTITY>> CM_ACCOUNT_KT_Search([FromBody] CM_ACCOUNT_KT_ENTITY input)
        {
            return await _accountKTAppService.CM_ACCOUNT_KT_Search(input);
        }

        [HttpGet]
        public async Task<CM_ACCOUNT_KT_ENTITY> CM_ACCOUNT_KT_ById(string id)
        {
            return await _accountKTAppService.CM_ACCOUNT_KT_ById(id);
        }
    }
}
