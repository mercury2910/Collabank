using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Controllers;
using Common.gAMSPro.Intfs.Terms;
using Common.gAMSPro.Intfs.Terms.Dto;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Common.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]
    public  class TermController : AbpController
    {
        private readonly ITermAppService termAppService;

        public TermController(ITermAppService termAppService)
        {
            this.termAppService = termAppService;
        }

        [HttpPost]
        public async Task<PagedResultDto<CM_TERM_ENTITY>>CM_TERM_Search([FromBody]CM_TERM_ENTITY filterInput)
        {
            return await termAppService.CM_TERM_Search(filterInput);
        }

        [HttpPost]
        public async Task<IDictionary<string, object>> CM_TERM_Ins([FromBody] CM_TERM_ENTITY input)
        {
            return await termAppService.CM_TERM_Ins(input);
        }

        [HttpPost]
        public async Task<IDictionary<string, object>> CM_TERM_Upd([FromBody] CM_TERM_ENTITY input)
        {
            return await termAppService.CM_TERM_Upd(input);
        }

        [HttpGet]
        public async Task<CM_TERM_ENTITY> CM_TERM_ById(string id)
        {
            return await termAppService.CM_TERM_ById(id);
        }

        [HttpPost]
        public async Task<IDictionary<string, object>> CM_TERM_Del(string id)
        {
            return await termAppService.CM_TERM_Del(id);
        }

        [HttpPost]
        public async Task<IDictionary<string, object>> CM_TERM_App(string id, string currentUserName)
        {
            return await termAppService.CM_TERM_App(id, currentUserName);
        }

        [HttpPost]
        public async Task<PagedResultDto<CM_TERM_ENTITY>> CM_TERM_SearchParam([FromBody] CM_TERM_ENTITY filterInput)
        {
            return await termAppService.CM_TERM_SearchParam(filterInput);
        }
    }
}
