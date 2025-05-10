using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Actions.Dto;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Actions
{
    public interface IActionService : IApplicationService
    {
        Task<ActionEntity> GetActionById(int id);
        Task<List<GetActionDto>> GetActionByProcessId(int processId, string role);
        Task<PagedResultDto<ActionEntity>> GetActionListFilter(ActionFilterDto input);
        Task<ResultDto> CreateAction(CreateActionDto input);
        Task<ResultDto> UpdateAction(UpdateActionDto input);
        Task<ResultDto> DeleteActionById(int id);
        Task<ResultDto> ApproveAction(int id);
    }
}