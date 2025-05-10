using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Reasons.Dto;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Reasons
{
    public interface IReasonAppService : IApplicationService
    {
        Task<ReasonDto> GetReasonById(int id);
        Task<List<GetReasonDto>> GetReasonByActionId(int actionId);
        Task<PagedResultDto<ReasonDto>> GetReasonListFilter(ReasonListFilterDto input);
        Task<ResultDto> CreateReason(CreateReasonDto input);
        Task<ResultDto> UpdateReason(UpdateReasonDto input);
        Task<ResultDto> DeleteReasonById(int id);
        Task<ResultDto> ApproveReason(int id);
    }
}