using Abp.Application.Services;
using Collateral.gAMSPro.Process.Dto;
using Collateral.gAMSPro.Utils;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Rules
{
    public interface IRuleService : IApplicationService
    {
        Task<ResultDto> ApplyRules(HandleProcessDto input);
    }
}
