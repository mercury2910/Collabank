using Collateral.gAMSPro.Process.Dto;
using Collateral.gAMSPro.Utils;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Rules
{
    public class RuleAppService : gAMSProCollateralAppServiceBase, IRuleAppService
    {
        private readonly IRuleService _ruleService;
        public RuleAppService(IRuleService ruleService)
        {
            _ruleService = ruleService;
        }

        public async Task<ResultDto> ApplyRules(HandleProcessDto input)
        {
            input.Updater = GetCurrentUser().UserName;
            return await _ruleService.ApplyRules(input);
        }
    }
}
