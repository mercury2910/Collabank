using Abp.Application.Services.Dto;
using Common.gAMSPro.SupplierTypes;
using Common.gAMSPro.SupplierTypes.Dto;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Common.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]
    public class SupplierTypeController : CoreAmsProControllerBase
    {
        readonly ISupplierTypeAppService supplierTypeAppService;

        public SupplierTypeController(ISupplierTypeAppService supplierTypeAppService)
        {
            this.supplierTypeAppService = supplierTypeAppService;
        }

        [HttpPost]
        public async Task<PagedResultDto<CM_SUPPLIERTYPE_ENTITY>> CM_SUPPLIERTYPE_Search([FromBody]CM_SUPPLIERTYPE_ENTITY input)
        {
            return await supplierTypeAppService.CM_SUPPLIERTYPE_Search(input);
        }

        [HttpPost]
        public async Task<InsertResult> CM_SUPPLIERTYPE_Ins([FromBody]CM_SUPPLIERTYPE_ENTITY input)
        {
            return await supplierTypeAppService.CM_SUPPLIERTYPE_Ins(input);
        }

        [HttpPost]
        public async Task<InsertResult> CM_SUPPLIERTYPE_Upd([FromBody]CM_SUPPLIERTYPE_ENTITY input)
        {
            return await supplierTypeAppService.CM_SUPPLIERTYPE_Upd(input);
        }

        [HttpGet]
        public async Task<CM_SUPPLIERTYPE_ENTITY> CM_SUPPLIERTYPE_ById(string id)
        {
            return await supplierTypeAppService.CM_SUPPLIERTYPE_ById(id);
        }

        [HttpDelete]
        public async Task<CommonResult> CM_SUPPLIERTYPE_Del(string id)
        {
            return await supplierTypeAppService.CM_SUPPLIERTYPE_Del(id);
        }

        [HttpPost]
        public async Task<CommonResult> CM_SUPPLIERTYPE_App(string id, string currentUserName)
        {
            return await supplierTypeAppService.CM_SUPPLIERTYPE_App(id, currentUserName);
        }
    }
}
