using System.Threading.Tasks;
using Collateral.gAMSPro.Process.Dto;
using Collateral.gAMSPro.Utils;
using Collateral.gAMSPro.Consts;
using Collateral.gAMSPro.Process;
using Collateral.gAMSPro.ProcessStepActions;
using System.Linq;
using RulesEngine.Models;
using Collateral.gAMSPro.ProcessSteps;
using Collateral.gAMSPro.Actions;
using System.Web.WebPages;
using Collateral.gAMSPro.Reasons;
using Collateral.gAMSPro.Actions.Dto;
using Collateral.gAMSPro.ProcessSteps.Dto;
using Collateral.gAMSPro.Reasons.Dto;
using System.Collections.Generic;
using Collateral.gAMSPro.Cache;
using Collateral.gAMSPro.Exceptions;
using Serilog;
using System;
using Abp.BackgroundJobs;
using Collateral.gAMSPro.JobQueues;

namespace Collateral.gAMSPro.Rules
{
    public class RuleService : gAMSProCollateralAppServiceBase, IRuleService
    {
        private readonly IBackgroundJobManager _backgroundJobManager;
        private readonly RulesEngine.RulesEngine _rulesEngine;
        private readonly IRuleProvider _ruleProvider;
        private readonly IRuleAction _ruleAction;
        private readonly IProcessService _processService;
        private readonly IProcessStepActionService _processStepActionService;
        private readonly IProcessStepService _processStepService;
        private readonly IActionService _actionService;
        private readonly IReasonService _reasonService;
        private readonly ICacheService _cacheService;

        public RuleService(
            IBackgroundJobManager backgroundJobManager,
            IRuleProvider ruleProvider,
            IRuleAction ruleAction,
            IProcessService processService,
            IProcessStepActionService processStepActionService,
            IProcessStepService processStepService,
            IActionService actionService,
            IReasonService reasonService,
            ICacheService cacheService
        )
        {
            _backgroundJobManager = backgroundJobManager;
            _ruleProvider = ruleProvider;
            _ruleAction = ruleAction;
            _processService = processService;
            _processStepActionService = processStepActionService;
            _processStepService = processStepService;
            _actionService = actionService;
            _reasonService = reasonService;
            _cacheService = cacheService;


            // Load the workflows from the rule provider
            var workflows = _ruleProvider.GetRules();

            // Initialize RulesEngine with the workflows
            _rulesEngine = new RulesEngine.RulesEngine(workflows.ToArray());
        }

        #region Public method

        public async Task<ResultDto> ApplyRules(HandleProcessDto input)
        {
            // Asynchronously get the process step actions by the process's progress ID
            var process = await _processService.GetProcessById(input.ProcessId);
            var progressId = process.ProgressId.Value;

            // Find the first process step action that matches the process's status ID and the input's action ID
            var processStepActions = await _processStepActionService.GetProcessStepActionByStepId(progressId);
            var matchingStepAction = processStepActions.FirstOrDefault(
                processStepAction => processStepAction.StatusId == process.StatusId &&
                                     processStepAction.ActionId == input.ActionId
            );

            var isValidAction = await ValidateAction(input, process);
            if(!isValidAction)
            {
                return Result.Failure(RuleErrors.InvalidAction);
            }
      
            // Create a new rule parameter with the matching step action
            var rule = new RuleParameter(RuleParameterConsts.POST_PROCESS_PARAMETER, matchingStepAction);

            // Asynchronously execute all rules with the given rule parameter
            var resultList = await _rulesEngine.ExecuteAllRulesAsync(WorkflowNameConsts.POST_PROCESS, rule);

            // Check success for rule
            foreach (var result in resultList)
            {
                if (result.IsSuccess)
                {
                    // Use Serilog's message template syntax
                    Log.Information("Rule - {@RuleName}, Result - {IsSuccess}", result.Rule.RuleName, result.IsSuccess);
                    switch (result.Rule.RuleName)
                    {
                        case RuleNameConsts.STATUS_CHANGE:
                            await _ruleAction.HandleStatus(process, matchingStepAction, input);
                            break;
                        case RuleNameConsts.STEP_CHANGE:
                            await _ruleAction.HandleStep(process, matchingStepAction, input);
                            break;
                        case RuleNameConsts.INFO_CHANGE:
                            await _ruleAction.HandleInformation(process, matchingStepAction, input);
                            break;
                        case RuleNameConsts.PROCESS_COMPLETION:
                            await _ruleAction.HandleProcessCompletion(process, matchingStepAction, input);
                            break;
                        case RuleNameConsts.FINISH:
                            await _ruleAction.HandleRequestCompletion(process, matchingStepAction, input);
                            break;
                        case RuleNameConsts.RE_DISTRIBUTE:
                            await _ruleAction.HandleReDistribution(process, matchingStepAction, input);
                            break;
                        default:
                            Log.Information("No action defined for rule: {@RuleName}.", result.Rule.RuleName);
                            break;
                    }
                }
            }

            await _cacheService.RemoveByPrefixAsync($"{CacheKeysConst.PROCESS_REQUEST}");
            await _cacheService.RemoveAsync($"{CacheKeysConst.PROCESS_REQUEST_HISTORY}-{process.Id}");
            await _cacheService.RemoveAsync($"{CacheKeysConst.PROCESS_HISTORY}-{CacheKeysConst.BY}-{CacheKeysConst.REQUEST}-{process.ReqId}");

            await _backgroundJobManager.EnqueueAsync<AutoProcessJobs, int>(input.ProcessId);

            return Result.Success(input.ProcessId);
        }
        #endregion

        #region Private method

        private async Task<bool> ValidateAction(HandleProcessDto input, ProcessEntity process)
        {
            if (process == null)
            {
                return false;
            } else if (DateTime.Now < process.ExecTime)
            {
                return false;
            }


            var processStep = await _processStepService.GetProcessStepEntityById(process.ProgressId.Value);
            var action = await _actionService.GetActionById(input.ActionId);
            var reasons = await _reasonService.GetReasonByActionId(input.ActionId);

            // Perform common validations
            bool commonValidations = await IsValidAction(input, process) &&
                                     IsValidReason(input, action) &&
                                     IsValidReasonId(input, reasons);

            if (input.Isprivileged)
            {
                return commonValidations;
            }

            // Perform additional validations for non-privileged users
            bool additionalValidations = IsValidImage(input, processStep) &&
                                         IsValidPosition(input, processStep);

            return commonValidations && additionalValidations;
        }

        private async Task<bool> IsValidAction(HandleProcessDto input, ProcessEntity process)
        {
            return await _processStepActionService.IsActionInProcessStep(input.ActionId, process.ProgressId);
        }

        private bool IsValidReason(HandleProcessDto input, ActionEntity action)
        {
            return !(action.RequiredReason && (input.ReasonId == null || input.ReasonContent.IsEmpty()));
        }

        private bool IsValidImage(HandleProcessDto input, ProcessStepEntity processStep)
        {
            if (processStep.RequiredImage && !input.Images.Any())
            {
                return false;
            }
            return true;
        }

        private bool IsValidPosition(HandleProcessDto input, ProcessStepEntity processStep)
        {
            return !(processStep.RequiredPosition && input.Coordinates.IsEmpty());
        }

        private bool IsValidReasonId(HandleProcessDto input, List<GetReasonDto> reasons)
        {
            var reasonIds = reasons.Select(reason => reason.Id).ToList();
            return input.ReasonId == null || reasonIds.Contains(input.ReasonId.Value);
        }


        #endregion
    }
}