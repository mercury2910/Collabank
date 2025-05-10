using Abp.Application.Services.Dto;
using Common.gAMSPro.GoodsTypeReals;
using Common.gAMSPro.GoodsTypeReals.Dto;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Common.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]
    public class GoodsTypeRealController : CoreAmsProControllerBase
    {
        private readonly IGoodsTypeRealAppService goodsTypeRealAppService;

        public GoodsTypeRealController(IGoodsTypeRealAppService goodsTypeRealAppService)
        {
            this.goodsTypeRealAppService = goodsTypeRealAppService;
        }

        [HttpPost]
        public async Task<PagedResultDto<CM_GOODSTYPE_REAL_ENTITY>> CM_GOODSTYPE_REAL_Search([FromBody]CM_GOODSTYPE_REAL_ENTITY input)
        {
            return await goodsTypeRealAppService.CM_GOODSTYPE_REAL_Search(input);
        }

        [HttpPost]
        public async Task<FileDto> CM_GOODSTYPE_REAL_ToExcel([FromBody]CM_GOODSTYPE_REAL_ENTITY input)
        {
            return await goodsTypeRealAppService.CM_GOODSTYPE_REAL_ToExcel(input);
        }

        [HttpPost]
        public async Task<IDictionary<string, object>> CM_GOODSTYPE_REAL_Ins([FromBody]CM_GOODSTYPE_REAL_ENTITY input)
        {
            return await goodsTypeRealAppService.CM_GOODSTYPE_REAL_Ins(input);
        }

        [HttpPost]
        public async Task<IDictionary<string, object>> CM_GOODSTYPE_REAL_Upd([FromBody]CM_GOODSTYPE_REAL_ENTITY input)
        {
            return await goodsTypeRealAppService.CM_GOODSTYPE_REAL_Upd(input);
        }

        [HttpGet]
        public async Task<CM_GOODSTYPE_REAL_ENTITY> CM_GOODSTYPE_REAL_ById(string id)
        {
            return await goodsTypeRealAppService.CM_GOODSTYPE_REAL_ById(id);
        }

        [HttpPost]
        public async Task<IDictionary<string, object>> CM_GOODSTYPE_REAL_Del(string id)
        {
            return await goodsTypeRealAppService.CM_GOODSTYPE_REAL_Del(id);
        }

        [HttpPost]
        public async Task<IDictionary<string, object>> CM_GOODSTYPE_REAL_Appr(string id, string currentUserName)
        {
            return await goodsTypeRealAppService.CM_GOODSTYPE_REAL_Appr(id, currentUserName);
        }

        [HttpGet]
        public string GetClientIpAddress()
        {
            return Request.HttpContext.Connection.RemoteIpAddress.ToString();
        }
    }
}
