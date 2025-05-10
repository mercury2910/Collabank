using Abp;
using Collateral.gAMSPro.Consts;
using Newtonsoft.Json;
using RulesEngine.Models;
using Serilog;
using System;
using System.Collections.Generic;
using System.IO;

namespace Collateral.gAMSPro.Rules
{
    public class RuleProvider : IRuleProvider
    {
        public List<Workflow> GetRules()
        {
            try
            {
                var rulesJson = File.ReadAllText(RuleConsts.JSON_RULE);

                if (string.IsNullOrEmpty(rulesJson))
                {
                    Log.Error("Rules is null or empty");
                    throw new AbpException("Can not apply rules !");
                }

                return JsonConvert.DeserializeObject<List<Workflow>>(rulesJson);
            }
            catch (Exception ex)
            {
                Log.Error("An error occurred while getting rules", ex);
                throw;
            }
        }
    }
}
