using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Utils;
using Collateral.gAMSPro.RequestTypes.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic;
using Collateral.gAMSPro.RequestTypes;

namespace Collateral.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]

    public class RequestTypeController : CollateralControllerBase
    {
        private readonly IRequestTypeAppService _requestTypeAppService;
        public RequestTypeController(IRequestTypeAppService requestTypeAppService)
        {
            _requestTypeAppService = requestTypeAppService;
        }

        [HttpGet]
        public Task<RequestTypeEntity> GetRequestTypeById(int id)
        {
            return _requestTypeAppService.GetRequestTypeById(id);
        }

        [HttpGet]
        public Task<List<string>> GetRequestTypeNameList()
        {
            return _requestTypeAppService.GetRequestTypeNameList();
        }

        [HttpGet]
        public Task<PagedResultDto<RequestTypeEntity>> GetRequestTypeListFilter(RequestTypeFilterDto input)
        {
            return _requestTypeAppService.GetRequestTypeListFilter(input);
        }

        [HttpPost]
        public Task<ResultDto> CreateRequestType([FromBody] CreateRequestTypeDto input)
        {
            return _requestTypeAppService.CreateRequestType(input);
        }

        [HttpPut]
        public Task<ResultDto> UpdateRequestType([FromBody] UpdateRequestTypeDto input)
        {
            return _requestTypeAppService.UpdateRequestType(input);
        }

        [HttpDelete]
        public Task<ResultDto> DeleteRequestTypeById(int id)
        {
            return _requestTypeAppService.DeleteRequestTypeById(id);
        }

        [HttpPatch]
        public Task<ResultDto> ApproveRequestType(int id)
        {
            return _requestTypeAppService.ApproveRequestType(id);
        }
    }
}