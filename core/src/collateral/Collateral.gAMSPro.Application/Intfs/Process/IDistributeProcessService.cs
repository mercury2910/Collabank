using Abp.Application.Services;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Process
{
    public interface IDistributeProcessService : IApplicationService
    {
        Task<ResultDto> DistributeProcess(List<int> processIds);
        Task<ResultDto> CancelDistributeProcess(List<int> processIds);
    }
}
