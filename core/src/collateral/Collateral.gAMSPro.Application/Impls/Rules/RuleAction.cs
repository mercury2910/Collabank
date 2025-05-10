using Collateral.gAMSPro.Consts;
using Collateral.gAMSPro.Process.Dto;
using Collateral.gAMSPro.ProcessHistory;
using Collateral.gAMSPro.ProcessHistory.Dto;
using Collateral.gAMSPro.ProcessStepActions.Dto;
using Collateral.gAMSPro.ProcessStepRequestTypes;
using Collateral.gAMSPro.RequestTypes;
using Collateral.gAMSPro.Utils;
using Serilog;
using System.Linq;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Rules
{
    public class RuleAction : gAMSProCollateralAppServiceBase, IRuleAction
    {
        private readonly IProcessHistoryService _processHistoryService;
        private readonly IRequestTypeService _requestTypeService;
        private readonly IProcessStepRequestTypeService _prcoessStepRequestTypeService;
        public RuleAction(
            IProcessHistoryService processHistoryService,
            IRequestTypeService requestTypeService,
            IProcessStepRequestTypeService prcoessStepRequestTypeService
        )
        {
            _processHistoryService = processHistoryService;
            _requestTypeService = requestTypeService;
            _prcoessStepRequestTypeService = prcoessStepRequestTypeService;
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
        private async Task CreateHistory(ProcessEntity process, ProcessStepActionEntity processStepAction, HandleProcessDto input)
        {
            var history = new CreateProcessHistoryDto(process, processStepAction, input);
            await _processHistoryService.CreateProcessHistory(history);
        }

        private async Task<int?> GetNextStep(int reqTypeId, int? progressId)
        {
            // Asynchronously get the request type by its ID
            var requestType = await _requestTypeService.GetRequestTypeById(reqTypeId);
            if (requestType == null)
            {
                return null;
            }

            var processStepRequestTypes = await _prcoessStepRequestTypeService.GetProcessStepRequestByReqTypeId(reqTypeId);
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

        #endregion
    }
}
