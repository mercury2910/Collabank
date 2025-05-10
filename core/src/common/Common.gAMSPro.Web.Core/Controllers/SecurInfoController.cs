using Abp.Application.Services.Dto;
using Common.gAMSPro.Intfs.SecurInfo;
using Common.gAMSPro.Intfs.SecurInfo.Dto;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Common.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]
    public class SecurInfoController : CoreAmsProControllerBase
    {
        private readonly ISecurInfoAppService _iSecurAppService;

        public SecurInfoController(ISecurInfoAppService iSecurAppService)
        {
            this._iSecurAppService = iSecurAppService;
        }

        [HttpPost]
        public async Task<IDictionary<string, object>> CM_SECUR_INFO_Ins([FromBody] CM_SECUR_INFO_ENTITY input)
        {
            return await _iSecurAppService.CM_SECUR_INFO_Ins(input);
        }

        [HttpPost]
        public async Task<IDictionary<string, object>> CM_SECUR_INFO_Upd([FromBody] CM_SECUR_INFO_ENTITY input)
        {
            return await _iSecurAppService.CM_SECUR_INFO_Upd(input);
        }

        [HttpPost]
        public async Task<IDictionary<string, object>> CM_SECUR_INFO_Del(string id)
        {
            return await _iSecurAppService.CM_SECUR_INFO_Del(id);
        }

        [HttpPost]
        public async Task<IDictionary<string, object>> CM_SECUR_INFO_Appr(string id, string currentUserName)
        {
            return await _iSecurAppService.CM_SECUR_INFO_Appr(id, currentUserName);
        }

        [HttpPost]
        public async Task<PagedResultDto<CM_SECUR_INFO_ENTITY>> CM_SECUR_INFO_Search([FromBody] CM_SECUR_INFO_ENTITY input)
        {
            return await _iSecurAppService.CM_SECUR_INFO_Search(input);
        }

        [HttpGet]
        public async Task<CM_SECUR_INFO_ENTITY> CM_SECUR_INFO_ById(string id)
        {
            return await _iSecurAppService.CM_SECUR_INFO_ById(id);
        }

        [HttpGet]
        public async Task<List<CM_SECUR_INFO_ENTITY>> CM_SECUR_INFO_List()
        {
            return await _iSecurAppService.CM_SECUR_INFO_List();
        }

        [HttpGet]
        public async Task<List<CM_SECUR_INFO_ENTITY>> CM_SECUR_INFO_ListAvailable()
        {
            return await _iSecurAppService.CM_SECUR_INFO_ListAvailable();
        }
    }
}
