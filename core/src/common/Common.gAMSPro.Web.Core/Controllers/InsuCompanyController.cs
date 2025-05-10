using Abp.Application.Services.Dto;
using Common.gAMSPro.InsuCompanies;
using Common.gAMSPro.InsuCompanies.Dto;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Common.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]
    public class InsuCompanyController : CoreAmsProControllerBase
    {
        private readonly IInsuCompanyAppService insuCompanyAppService;

        public InsuCompanyController(IInsuCompanyAppService insuCompanyAppService)
        {
            this.insuCompanyAppService = insuCompanyAppService;
        }

        [HttpPost]
        public async Task<PagedResultDto<CM_INSU_COMPANY_ENTITY>> CM_INSU_COMPANY_Search([FromBody]CM_INSU_COMPANY_ENTITY input)
        {
            return await insuCompanyAppService.CM_INSU_COMPANY_Search(input);
        }

        [HttpPost]
        public async Task<InsertResult> CM_INSU_COMPANY_Ins([FromBody]CM_INSU_COMPANY_ENTITY input)
        {
            return await insuCompanyAppService.CM_INSU_COMPANY_Ins(input);
        }

        [HttpPost]
        public async Task<InsertResult> CM_INSU_COMPANY_Upd([FromBody]CM_INSU_COMPANY_ENTITY input)
        {
            return await insuCompanyAppService.CM_INSU_COMPANY_Upd(input);
        }

        [HttpGet]
        public async Task<CM_INSU_COMPANY_ENTITY> CM_INSU_COMPANY_ById(string id)
        {
            return await insuCompanyAppService.CM_INSU_COMPANY_ById(id);
        }

        [HttpDelete]
        public async Task<CommonResult> CM_INSU_COMPANY_Del(string id)
        {
            return await insuCompanyAppService.CM_INSU_COMPANY_Del(id);
        }

        [HttpPost]
        public async Task<CommonResult> CM_INSU_COMPANY_App(string id, string currentUserName)
        {
            return await insuCompanyAppService.CM_INSU_COMPANY_App(id, currentUserName);
        }
    }
}
