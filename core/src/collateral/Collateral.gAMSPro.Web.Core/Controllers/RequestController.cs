using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Dependency;
using Collateral.gAMSPro.Consts;
using Collateral.gAMSPro.ProcessHistory.Dto;
using Collateral.gAMSPro.Requests;
using Collateral.gAMSPro.Requests.Dto;
using Collateral.gAMSPro.Utils;
using GSOFTcore.gAMSPro.ProcedureHelpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]

    public class RequestController : CollateralControllerBase
    {
        private readonly IRequestAppService _requestAppService;
        protected IStoreProcedureProvider storeProcedureProvider;

        public RequestController(IRequestAppService requestAppService)
        {
            _requestAppService = requestAppService;
            storeProcedureProvider = IocManager.Instance.Resolve<IStoreProcedureProvider>();

        }

        [HttpGet]
        public Task<GetRequestDto> GetRequestById(int id)
        {
            return _requestAppService.GetRequestById(id);
        }

        [HttpGet]
        public async Task<List<GetRequestInfoDto>> GetRequestByReqCode(string reqCode)
        {
            var result = await storeProcedureProvider
            .GetDataFromStoredProcedure<GetRequestInfoDto>(collateralStoreProcedureConsts.TSDB_REQUEST_ByReqCode, new
            {
                ReqCode = reqCode
            });
            return result;
        }

        [HttpGet]
        public Task<PagedResultDto<GetRequestDto>> GetRequestListFilter(RequestFilterDto input)
        {
            return _requestAppService.GetRequestListFilter(input);
        }

        [HttpGet]
        public Task<PagedResultDto<GetProcessHistoryDto>> GetRequestHistory(ProcessHistoryFilterDto input)
        {
            return _requestAppService.GetRequestHistory(input);
        }

        [HttpPost]
        public Task<ResultDto> CreateRequest([FromBody] CreateRequestDto input)
        {
            return _requestAppService.CreateRequest(input);
        }

        [HttpPut]
        public Task<ResultDto> UpdateRequest([FromBody] UpdateRequestDto input)
        {
            return _requestAppService.UpdateRequest(input);
        }

        [HttpPatch]
        public Task<ResultDto> ApproveRequest(int id)
        {
            return _requestAppService.ApproveRequest(id);
        }
    }
}
