using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.RequestTypes.Dto;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.RequestTypes
{
    public interface IRequestTypeAppService : IApplicationService
    {
        Task<RequestTypeEntity> GetRequestTypeById(int id);
        Task<List<string>> GetRequestTypeNameList();
        Task<PagedResultDto<RequestTypeEntity>> GetRequestTypeListFilter(RequestTypeFilterDto input);
        Task<ResultDto> CreateRequestType(CreateRequestTypeDto input);
        Task<ResultDto> UpdateRequestType(UpdateRequestTypeDto input);
        Task <ResultDto>DeleteRequestTypeById(int id);
        Task<ResultDto> ApproveRequestType(int id);
    }
}