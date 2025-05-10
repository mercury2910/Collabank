using Abp.Application.Services.Dto;
using Common.gAMSPro.GoodsTypes;
using Common.gAMSPro.GoodsTypes.Dto;
using Core.gAMSPro.Utils;
using gAMS_Collabank.Web.Services;
using GSOFTcore.gAMSPro.Core;
using GSOFTcore.gAMSPro.Dto;
using Microsoft.AspNetCore.Mvc;
using STB.HDDT.EntityFramework;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Common.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]
    public class GoodsTypeController : CoreAmsProControllerBase
    {
        private readonly IGoodsTypeAppService goodsTypeAppService;

        private readonly IEncryptDataGS encryptDataGS;
		IClientConnection clientConnection;


		public GoodsTypeController(IGoodsTypeAppService goodsTypeAppService, IEncryptDataGS encryptDataGS, IClientConnection clientConnection)
        {
            this.goodsTypeAppService = goodsTypeAppService;
            this.encryptDataGS = encryptDataGS;
			this.clientConnection = clientConnection;
		}

		//[HttpPost]
		//public void GetCode(string appid, string seccode)
		//{
		//	int a = 5;
		//}

		//public async Task SamplePost()
		//{
		//	var client = new HttpClient();
		//	var clientRequestContent = "appid=1122&seccode=50daf88954ed4d0fa172000850239f81.uIqHvzn8bqNmCROC3d%2fYdiAYdelh3ci07OaYBZUxThZpgbn6bP8Sy3N%2bA%2fPYENjVRHII%2boJnMwKyRRB16JjNjC6Kz2IysB4XsyLQfNi0nA2mY8cWj7gkLzTgu7Ea8tvj7irBDJuH5xisS4eAfH%2bynrVIj6tkVX6%2bLXLCHLDiqwg%3d";
		//	var content = new StringContent(clientRequestContent, Encoding.UTF8, "application/x-www-form-urlencoded");
		//	var post = await client.PostAsync("https://localhost:44383/api/GoodsType/GetCode", content, new CancellationToken(false));
		//	var resultContent = await post.Content.ReadAsStringAsync();
		//}

		[HttpPost]
        public async Task<PagedResultDto<CM_GOODSTYPE_ENTITY>> CM_GOODSTYPE_Search([FromBody]CM_GOODSTYPE_ENTITY input)
        {
            return await goodsTypeAppService.CM_GOODSTYPE_Search(input);
        }
        [HttpPost]
        public async Task<PagedResultDto<CM_GOODSTYPE_ENTITY>> CM_GOODSTYPE_KH_Search([FromBody]CM_GOODSTYPE_ENTITY input)
        {
            return await goodsTypeAppService.CM_GOODSTYPE_KH_Search(input);
        }
        [HttpPost]
        public async Task<InsertResult> CM_GOODSTYPE_Ins([FromBody]CM_GOODSTYPE_ENTITY input)
        {
            return await goodsTypeAppService.CM_GOODSTYPE_Ins(input);
        }

        [HttpPost]
        public async Task<InsertResult> CM_GOODSTYPE_Upd([FromBody]CM_GOODSTYPE_ENTITY input)
        {
            return await goodsTypeAppService.CM_GOODSTYPE_Upd(input);
        }

        [HttpGet]
        public async Task<CM_GOODSTYPE_ENTITY> CM_GOODSTYPE_ById(string id)
        {
            return await goodsTypeAppService.CM_GOODSTYPE_ById(id);
        }

        [HttpDelete]
        public async Task<CommonResult> CM_GOODSTYPE_Del(string id)
        {
            return await goodsTypeAppService.CM_GOODSTYPE_Del(id);
        }

        [HttpPost]
        public async Task<CommonResult> CM_GOODSTYPE_App(string id, string currentUserName)
        {
            return await goodsTypeAppService.CM_GOODSTYPE_App(id, currentUserName);
        }

        [HttpGet]
        public async Task<string> GetConnectionStringDecryption()
        {
            return await clientConnection.GetConnectionString();
        }

        [HttpGet]
        public string GetSampleConfig(string key)
        {
            return encryptDataGS.AppSettings(key);
        }

        [HttpGet]
        public string GetClientIpAddress()
        {
            return Request.HttpContext.Connection.RemoteIpAddress.ToString();
        }
    }
}
