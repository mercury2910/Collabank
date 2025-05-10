using Abp.BackgroundJobs;
using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Collateral.gAMSPro.Actions.Dto;
using Collateral.gAMSPro.Cache;
using Collateral.gAMSPro.Consts;
using Collateral.gAMSPro.Exceptions;
using Collateral.gAMSPro.Files.Dto;
using Collateral.gAMSPro.Models;
using Collateral.gAMSPro.Process.Dto;
using Collateral.gAMSPro.ProcessHistory.Dto;
using Collateral.gAMSPro.ProcessStepActions.Dto;
using Collateral.gAMSPro.ProcessStepRequestTypes.Dto;
using Collateral.gAMSPro.Rules;
using Collateral.gAMSPro.Utils;
using GSOFTcore.gAMSPro.ProcedureHelpers;
using Hangfire;
using RulesEngine.Models;
using Serilog;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.JobQueues
{
    [Queue("auto_process")]
    public class AutoProcessJobs : AsyncBackgroundJob<int>, ITransientDependency
    {
        protected IStoreProcedureProvider storeProcedureProvider;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly RulesEngine.RulesEngine _rulesEngine;
        private readonly IRuleProvider _ruleProvider;

        private IRepository<TSDB_REQUESTTYPE, int> _requestTypeRepository;
        private readonly ICacheService _cacheService;

        public AutoProcessJobs(
            IRepository<TSDB_REQUESTTYPE, int> requestTypeRepository,
            ICacheService cacheService,
            IRuleProvider ruleProvider
        )
        {
            storeProcedureProvider = IocManager.Instance.Resolve<IStoreProcedureProvider>();
            _unitOfWorkManager = IocManager.Instance.Resolve<IUnitOfWorkManager>();

            _requestTypeRepository = requestTypeRepository;
            _cacheService = cacheService;

            _ruleProvider = ruleProvider;

            // Load the workflows from the rule provider
            var workflows = _ruleProvider.GetRules();

            // Initialize RulesEngine with the workflows
            _rulesEngine = new RulesEngine.RulesEngine(workflows.ToArray());
        }

        public override async Task ExecuteAsync(int processId)
        {
            // Asynchronously get the process step actions by the process's progress ID
            var process = await GetProcessById(processId);
            var action = await GetActionByName(ActionConsts.AUTO_PROCESS);
            if(action == null)
            {
                return;
            }

            // Find the first process step action that matches the process's status ID and the input's action ID
            var processStepActions = await GetProcessStepActionByStepId((int)process.ProgressId);
            var matchingStepAction = processStepActions.FirstOrDefault(
                processStepAction => processStepAction.StatusId == process.StatusId &&
                                     processStepAction.ActionId == action.Id
            );


            // Create a new rule parameter with the matching step action
            var rule = new RuleParameter(RuleParameterConsts.POST_PROCESS_PARAMETER, matchingStepAction);

            // Asynchronously execute all rules with the given rule parameter
            var resultList = await _rulesEngine.ExecuteAllRulesAsync(WorkflowNameConsts.POST_PROCESS, rule);

            var input = new HandleProcessDto
            {
                ProcessId = processId,
                ActionId = action.Id,
                Isprivileged = true,
            };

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
                            await HandleStatus(process, matchingStepAction, input);
                            break;
                        case RuleNameConsts.STEP_CHANGE:
                            await HandleStep(process, matchingStepAction, input);
                            break;
                        case RuleNameConsts.INFO_CHANGE:
                            await HandleInformation(process, matchingStepAction, input);
                            break;
                        case RuleNameConsts.PROCESS_COMPLETION:
                            await HandleProcessCompletion(process, matchingStepAction, input);
                            break;
                        case RuleNameConsts.FINISH:
                            await HandleRequestCompletion(process, matchingStepAction, input);
                            break;
                        case RuleNameConsts.RE_DISTRIBUTE:
                            await HandleReDistribution(process, matchingStepAction, input);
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
        }

        #region Public Method
        public async Task HandleStatus(ProcessEntity process, ProcessStepActionEntity processStepAction, HandleProcessDto input)
        {
            await UpdProcessStatus(process.Id, processStepAction.PostStatusId);
            await CreateHistory(process, processStepAction, input);
        }

        public async Task HandleStep(ProcessEntity process, ProcessStepActionEntity processStepAction, HandleProcessDto input)
        {
            var nextStep = await GetNextStep(process.ReqTypeId, process.ProgressId);

            // If the next step is not found, set equals to null
            if (nextStep == null)
            {
                await HandleProcessCompletion(process, processStepAction, input);
            }
            else
            {
                await UpdProcessStep(process.Id, nextStep);
                await CreateHistory(process, processStepAction, input);
            }
        }

        public async Task HandleInformation(ProcessEntity process, ProcessStepActionEntity processStepAction, HandleProcessDto input)
        {
            await UpdRequestState(process.ReqId, StateConsts.EDIT);
            await HandleStatus(process, processStepAction, input);
        }

        public async Task HandleProcessCompletion(ProcessEntity process, ProcessStepActionEntity processStepAction, HandleProcessDto input)
        {
            await UpdProcessCompletion(process.Id, processStepAction.PostStatusId);
            await CreateHistory(process, processStepAction, input);
        }

        public async Task HandleRequestCompletion(ProcessEntity process, ProcessStepActionEntity processStepAction, HandleProcessDto input)
        {
            await UpdRequestCompletion(process.ReqId);
            await UpdProcessStatus(process.Id, processStepAction.PostStatusId);
            await CreateHistory(process, processStepAction, input);
        }

        public async Task HandleReDistribution(ProcessEntity process, ProcessStepActionEntity processStepAction, HandleProcessDto input)
        {
            await UpdProcessRefuse(process.Id, processStepAction.PostStatusId);
            await UpdRequestState(process.ReqId, StateConsts.RE_DISTRIBUTE);
            await CreateHistory(process, processStepAction, input);
        }
        #endregion

        #region Private Method
        public async Task<TSDB_REQUESTTYPE> GetRequestTypeById(int id)
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                // Generate a unique cache key for this request
                string cacheKey = CacheKeys.GetRequestTypeOriginByIdKey(id);

                // Try to get the result from the cache
                var result = await _cacheService.GetAsync<TSDB_REQUESTTYPE>(cacheKey);

                if (result == null)
                {
                    // If the result was not in the cache, get it from the stored procedure
                    result = await _requestTypeRepository.GetAsync(id);

                    // Store the result in the cache
                    await _cacheService.SetAsync(cacheKey, result);
                }
                uow.Complete();
                return result;
            }
        }

        private async Task<List<ProcessStepRequestTypeEntity>> GetProcessStepRequestByReqTypeId(int reqTypeId)
        {
            var parameters = new { ReqTypeId = reqTypeId };

            // Get the data from the stored procedure
            var result = await storeProcedureProvider
                .GetDataFromStoredProcedure<ProcessStepRequestTypeEntity>(collateralStoreProcedureConsts.TSDB_PROCESS_STEP_REQUESTTYPE_ByReqTypeId, parameters);

            return result;
        }

        private async Task<ResultDto> CreateProcessFiles(List<CreateProcessFileDto> inputs)
        {
            var filesJson = new JsonDto { Json = JsonSerializer.Serialize(inputs) };

            var result = (await storeProcedureProvider.GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_PROCESS_FILE_Ins, filesJson)).FirstOrDefault();
            if (result.Result == "-1")
            {
                Log.Error($"An error occurred while uploading the files: {result.ErrorDesc}");
            }

            return result;
        }

        private async Task<ResultDto> CreateHistory(ProcessEntity process, ProcessStepActionEntity processStepAction, HandleProcessDto input)
        {
            var history = new CreateProcessHistoryDto(process, processStepAction, input);
            history.Updater = ActionConsts.SYSTEM;

            var inputString = JsonSerializer.Serialize(history);
            var historyJson = new JsonDto { Json = inputString };
            var result = (await storeProcedureProvider.GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_PROCESS_HISTORY_Ins, historyJson)).FirstOrDefault();

            if (result.Result != "0")
            {
                Log.Error("The history with input: {@CreateProcessHistoryInput} can not create. Error: {@Error}", history, result.ErrorDesc);
                return Result.Failure(HistoryErrors.InsertFailure);
            }

            bool isResultIdNotEmpty = !string.IsNullOrEmpty(result.Id);
            bool areImagesNotEmpty = history.Images != null && history.Images.Any();

            if (isResultIdNotEmpty && areImagesNotEmpty)
            {
                if (int.TryParse(result.Id, out int processHistoryId))
                {
                    var files = history.Images
                        .Where(file => !string.IsNullOrEmpty(file))  // Only select non-empty FileId
                        .Select(file => new CreateProcessFileDto { ProcessHistoryId = processHistoryId, FileId = file })
                        .ToList();

                    if (files.Any())  // Only create ProcessFiles if there are any non-empty FileId
                    {
                        await CreateProcessFiles(files);
                    }
                }
            }

            // After creating the action, remove the related cache
            await _cacheService.RemoveByPrefixAsync($"{CacheKeysConst.PROCESS_REQUEST_HISTORY}-{history.ProcessId}");
            await _cacheService.RemoveByPrefixAsync($"{CacheKeysConst.PROCESS_HISTORY}-{CacheKeysConst.BY}-{CacheKeysConst.REQUEST}-{history.ReqId}");

            return result;
        }

        private async Task<int?> GetNextStep(int reqTypeId, int? progressId)
        {
            // Asynchronously get the request type by its ID
            var requestType = await GetRequestTypeById(reqTypeId);
            if (requestType == null)
            {
                return null;
            }

            var processStepRequestTypes = await GetProcessStepRequestByReqTypeId(reqTypeId);
            if (processStepRequestTypes == null)
            {
                return null;
            }

            // Get the step order from the request type
            var stepOrder = requestType.StepOrder;

            // Find the next step in the step order
            var currentProcessStepRequestType = processStepRequestTypes.FirstOrDefault(x => x.StepId == progressId && x.ReqTypeId == requestType.Id);

            var currentStepIndex = stepOrder.IndexOf((int)currentProcessStepRequestType.Id);

            if (currentStepIndex == -1 || currentStepIndex >= stepOrder.Count - 1)
            {
                return null;
            }

            var nextStepId = stepOrder[currentStepIndex + 1];

            return processStepRequestTypes.FirstOrDefault(x => x.Id == nextStepId).StepId;
        }

        private async Task<ResultDto> UpdRequestState(int reqId, string state)
        {
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_REQUEST_UpdState, new
                {
                    ReqId = reqId,
                    State = state,
                })).FirstOrDefault();

            if (result.Result != "0")
            {
                Log.Error($"An error occurred while update this state for request Id: {reqId}. Error: {result.ErrorDesc}");
            }
            return result;
        }

        private async Task<ResultDto> UpdProcessStatus(int processId, int statusId)
        {
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_PROCESS_UpdStatus, new
                {
                    ProcessId = processId,
                    StatusId = statusId
                })).FirstOrDefault();

            if (result.Result != "0")
            {
                Log.Error($"An error occurred while update this status for process Id: {processId}. Error: {result.ErrorDesc}");
            }
            return result;
        }

        private async Task<ResultDto> UpdProcessCompletion(int processId, int statusId)
        {
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_PROCESS_UpdCompletion, new
                {
                    ProcessId = processId,
                    StatusId = statusId,
                    State = StateConsts.FINISH
                })).FirstOrDefault();

            if (result.Result != "0")
            {
                Log.Error($"An error occurred while update completion for process Id: {processId}. Error: {result.ErrorDesc}");
            }
            return result;
        }

        private async Task<ResultDto> UpdProcessStep(int processId, int? stepId)
        {
            var parameter = new
            {
                ProcessId = processId,
                StepId = stepId
            };

            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_PROCESS_UpdStep, parameter)).FirstOrDefault();

            if (result.Result != "0")
            {
                Log.Error($"An error occurred while update step for process Id: {processId}. Error: {result.ErrorDesc}");
            }
            return result;
        }

        private async Task<ResultDto> UpdRequestCompletion(int reqId)
        {
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_REQUEST_UpdCompletion, new
                {
                    ReqId = reqId,
                    State = StateConsts.FINISH
                })).FirstOrDefault();

            if (result.Result != "0")
            {
                Log.Error($"An error occurred while update completion for request Id: {reqId}. Error: {result.ErrorDesc}");
            }
            return result;
        }

        private async Task<ResultDto> UpdProcessRefuse(int processId, int statusId)
        {
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_PROCESS_UpdCompletion, new
                {
                    ProcessId = processId,
                    StatusId = statusId,
                    State = StateConsts.REFUSE
                })).FirstOrDefault();

            if (result.Result != "0")
            {
                Log.Error($"An error occurred while update refuse for process Id: {processId}. Error: {result.ErrorDesc}");
            }
            return result;
        }

        private async Task<ActionEntity> GetActionByName(string actionName)
        {
            var parameters = new { ActionName = actionName };

            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetActionEntityByNameKey(actionName);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<ActionEntity>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                result = (await storeProcedureProvider
                    .GetDataFromStoredProcedure<ActionEntity>(collateralStoreProcedureConsts.TSDB_ACTION_ByActionName, parameters)).FirstOrDefault();

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task<List<ProcessStepActionEntity>> GetProcessStepActionByStepId(int stepId)
        {
            var parameters = new { StepId = stepId };

            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetProcessStepActionByStepIdKey(stepId);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<List<ProcessStepActionEntity>>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                result = await storeProcedureProvider
                    .GetDataFromStoredProcedure<ProcessStepActionEntity>(collateralStoreProcedureConsts.TSDB_PROCESS_STEP_ACTION_ByStepId, parameters);

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task<GetProcessDto> GetProcessById(int processId)
        {
            var parameter = new { Id = processId };

            // Get the data from the stored procedure
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<GetProcessDto>(collateralStoreProcedureConsts.TSDB_PROCESS_ById, parameter)).FirstOrDefault();

            return result;
        }
        #endregion
    }
}
