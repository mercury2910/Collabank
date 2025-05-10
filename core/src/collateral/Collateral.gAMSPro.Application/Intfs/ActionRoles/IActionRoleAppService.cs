using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.ActionRoles.Dto;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.ActionRoles
{
    public interface IActionRoleAppService : IApplicationService
    {
        Task<PagedResultDto<GetActionRoleDto>> GetActionRoleListFilter(ActionRoleFilterDto actionRoleFilter);
        Task<ResultDto> CreateActionRoles(List<CreateActionRoleDto> inputs);
        Task<ResultDto> UpdateActionRoles(List<UpdateActionRoleDto> inputs);
        Task<ResultDto> DeleteActionRoleByIds(List<int> ids);
    }
}
