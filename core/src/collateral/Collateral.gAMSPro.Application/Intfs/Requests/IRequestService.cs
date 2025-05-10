using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.ProcessHistory.Dto;
using Collateral.gAMSPro.Requests.Dto;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Requests
{
    public interface IRequestService : IApplicationService
    {
        Task<RequestEntity> GetRequestEntityById(int id);
        Task<GetRequestDto> GetRequestById(int id);
        Task<List<GetRequestInfoDto>> GetRequestByReqCode(string reqCode);
        Task<List<GetRequestDto>> GetRequestByProcessIds(List<int> processIds);
        Task<PagedResultDto<GetProcessHistoryDto>> GetRequestHistory(ProcessHistoryFilterDto input);
        Task<PagedResultDto<GetRequestDto>> GetRequestListFilter(GetRequestListFilterDto input);
        Task<ResultDto> CreateRequest(CreateRequestDto input);
        Task<ResultDto> ApproveRequest(int id);
        Task<ResultDto> UpdateRequest(UpdateRequestDto input);
    }
}
