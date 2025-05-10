using Abp.Application.Services;
using Collateral.gAMSPro.Process.Dto;
using Collateral.gAMSPro.Utils;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Rules
{
    public interface IRuleAppService : IApplicationService
    {
        Task<ResultDto> ApplyRules(HandleProcessDto input);
    }
}
