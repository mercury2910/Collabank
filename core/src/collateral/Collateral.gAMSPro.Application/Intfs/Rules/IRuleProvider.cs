using Abp.Application.Services;
using RulesEngine.Models;
using System.Collections.Generic;

namespace Collateral.gAMSPro.Rules
{
    public interface IRuleProvider : IApplicationService
    {
        List<Workflow> GetRules();
    }
}
