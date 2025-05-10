using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.ProcessStepRequestTypes.Dto;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.ProcessStepRequestTypes
{
    public interface IProcessStepRequestTypeService : IApplicationService
    {
        Task<ProcessStepRequestTypeEntity> GetProcessStepRequestTypeById(int id);
        Task<List<ProcessStepRequestTypeEntity>> GetProcessStepRequestByReqTypeId(int reqTypeId);
        Task<PagedResultDto<GetProcessStepRequestTypeDto>> GetProcessStepRequestTypeListFilter(ProcessStepRequestTypeFilterDto processStepRequestTypeFilter);
        Task<ResultDto> CreateProcessStepRequestTypes(List<CreateProcessStepRequestTypeDto> inputs);
        Task<ResultDto> UpdateProcessStepRequestTypes(List<UpdateProcessStepRequestTypeDto> inputs);
        Task<ResultDto> DeleteProcessStepRequestTypesByIds(List<int> ids);
    }
}
