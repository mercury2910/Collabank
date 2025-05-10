using Abp.Domain.Entities;
using Abp.Domain.Repositories;
using Collateral.gAMSPro.Consts;
using Collateral.gAMSPro.ProcessStepRequestTypes.Dto;
using Collateral.gAMSPro.Models;
using Collateral.gAMSPro.Process.Dto;
using Collateral.gAMSPro.Utils;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.RequestTypes;
using Abp.Extensions;
using Collateral.gAMSPro.Cache;
using Collateral.gAMSPro.Exceptions;
using Serilog;

namespace Collateral.gAMSPro.ProcessStepRequestTypes
{
    public class ProcessStepRequestTypeService : gAMSProCollateralAppServiceBase, IProcessStepRequestTypeService
    {
        private IRepository<TSDB_PROCESS_STEP_REQUESTTYPE, int> _processStepRequestTypeRepository;
        private readonly IRequestTypeService _requestTypeService;
        private readonly ICacheService _cacheService;

        public ProcessStepRequestTypeService(
            IRepository<TSDB_PROCESS_STEP_REQUESTTYPE, int> processStepRequestTypeRepository,
            IRequestTypeService requestTypeService,
            ICacheService cacheService
        )
        {
            _processStepRequestTypeRepository = processStepRequestTypeRepository;
            _requestTypeService = requestTypeService;
            _cacheService = cacheService;
        }

        #region Public Method

        public async Task<ProcessStepRequestTypeEntity> GetProcessStepRequestTypeById(int id)
        {
            var processStepRequestTypeEntity = await _processStepRequestTypeRepository.GetAsync(id) ?? throw new EntityNotFoundException($"No record found with Id:{id}");
            var processStepRequestTypeDto = ObjectMapper.Map<ProcessStepRequestTypeEntity>(processStepRequestTypeEntity);
            return processStepRequestTypeDto;
        }

        public async Task<PagedResultDto<GetProcessStepRequestTypeDto>> GetProcessStepRequestTypeListFilter(ProcessStepRequestTypeFilterDto processStepRequestTypeFilter)
        {
            // Serialize the filter and log it
            string filter = JsonSerializer.Serialize(processStepRequestTypeFilter);
            Logger.Debug(filter);

            // Get the data from the stored procedure
            var result = await storeProcedureProvider
                .GetDataFromStoredProcedure<GetProcessStepRequestTypeDto>(collateralStoreProcedureConsts.TSDB_PROCESS_STEP_REQUESTTYPE_Search, processStepRequestTypeFilter);

            return new PagedResultDto<GetProcessStepRequestTypeDto>
            {
                TotalCount = result.Any() ? result.First().TotalCount : 0,
                Items = result
            };
        }

        public async Task<List<ProcessStepRequestTypeEntity>> GetProcessStepRequestByReqTypeId(int reqTypeId)
        {
            var parameters = new { ReqTypeId = reqTypeId };

            // Get the data from the stored procedure
            var result = await storeProcedureProvider
                .GetDataFromStoredProcedure<ProcessStepRequestTypeEntity>(collateralStoreProcedureConsts.TSDB_PROCESS_STEP_REQUESTTYPE_ByReqTypeId, parameters);

            return result;
        }

        public async Task<ResultDto> CreateProcessStepRequestTypes(List<CreateProcessStepRequestTypeDto> inputs)
        {
            var reqTypeId = inputs.FirstOrDefault().ReqTypeId;

            var existingProcessSteps = await GetProcessStepRequestByReqTypeId(reqTypeId);
            bool isValid = ValidateProcessSteps(inputs.Cast<IProcessStepRequestType>().ToList(), existingProcessSteps);

            if (!isValid)
            {
                return Result.Failure(ProcessStepRequestTypeErrors.InsertFailure);
            }

            // Serialize the filter and log it
            var processStepRequestTypeListJson = new JsonDto { Json = JsonSerializer.Serialize(inputs) };

            // Get the data from the stored procedure
            var processStepRequestTypes = (await storeProcedureProvider
                    .GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_PROCESS_STEP_REQUESTTYPE_Ins, processStepRequestTypeListJson)).FirstOrDefault();

            await UpdateExecTime(reqTypeId);
            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.REQUEST_TYPE);

            return processStepRequestTypes;
        }

        public async Task<ResultDto> UpdateProcessStepRequestTypes(List<UpdateProcessStepRequestTypeDto> inputs)
        {

            // Serialize the filter and log it
            var reqTypeId = inputs.FirstOrDefault().ReqTypeId;
            var processStepRequestTypeListJson = new JsonDto { Json = JsonSerializer.Serialize(inputs) };

            var existingProcessSteps = await GetProcessStepRequestByReqTypeId(reqTypeId);
            bool isValid = ValidateProcessSteps(inputs.Cast<IProcessStepRequestType>().ToList(), existingProcessSteps);

            if (!isValid)
            {
                return Result.Failure(ProcessStepRequestTypeErrors.InsertFailure);
            }

            // Get the data from the stored procedure
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_PROCESS_STEP_REQUESTTYPE_Upd, processStepRequestTypeListJson)).FirstOrDefault();

            if (result.Result != "0")
            {
                Log.Error(result.ErrorDesc);
                return Result.Failure(ProcessStepRequestTypeErrors.UpdateFailure);
            }

            await UpdateExecTime(reqTypeId);
            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.REQUEST_TYPE);
            return result;
        }

        public async Task<ResultDto> DeleteProcessStepRequestTypesByIds(List<int> ids)
        {
            // Serialize the filter and log it
            var deleteProcessStepRequestTypesListJson = new JsonDto { Json = JsonSerializer.Serialize(ids) };

            // Get the data from the stored procedure
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_PROCESS_STEP_REQUESTTYPE_Del, deleteProcessStepRequestTypesListJson)).FirstOrDefault();

            if (result.Result != "0")
            {
                Log.Error(result.ErrorDesc);
                return Result.Failure(ProcessStepRequestTypeErrors.DeleteFailure);
            }

            if(!result.Id.IsNullOrEmpty())
            {
                await UpdateExecTime(int.Parse(result.Id));
            }
            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.REQUEST_TYPE);

            return result;
        }

        #endregion

        #region Private Method
        private bool ValidateProcessSteps(List<IProcessStepRequestType> processSteps, List<ProcessStepRequestTypeEntity> existingProcessSteps)
        {
            if (!processSteps.Any() ||
                processSteps.Count != processSteps.Select(step => step.StepId).Distinct().Count() ||
                processSteps.Count != processSteps.Select(step => step.ReqTypeId).Distinct().Count())
            {
                return false;
            }
            else
            {
                var existingStepIds = existingProcessSteps.Select(step => step.StepId).ToList();
                var newStepIds = processSteps.Select(step => step.StepId).ToList();

                if (existingStepIds.Intersect(newStepIds).Any())
                {
                    return false;
                }
            }

            return true;
        }

        private async Task<ResultDto> UpdateExecTime(int reqTypeId)
        {
            var processSteps = await GetProcessStepRequestByReqTypeId(reqTypeId);
            var totalTimeInProvince = 0;
            var totalTimeOutProvince = 0;
            var requiredCommitInProvince = processSteps.Any();
            var requiredCommitOutProvince = processSteps.Any();

            foreach (var processStep in processSteps)
            {
                if (processStep.TimeInProvince.HasValue)
                {
                    totalTimeInProvince += processStep.TimeInProvince.Value;
                }
                else
                {
                    requiredCommitInProvince = false;
                }

                if (processStep.TimeOutProvince.HasValue)
                {
                    totalTimeOutProvince += processStep.TimeOutProvince.Value;
                }
                else
                {
                    requiredCommitOutProvince = false;
                }
            }

            var execTimeJson = new
            {
                ReqTypeId = reqTypeId,
                TotalTimeInPronvince = totalTimeInProvince,
                TotalTimeOutPronvince = totalTimeOutProvince,
                RequiredCommitInProvince = requiredCommitInProvince,
                RequiredCommitOutProvince = requiredCommitOutProvince
            };

            // Get the data from the stored procedure
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_REQUESTTYPE_UpdExecTime, execTimeJson)).FirstOrDefault();

            if (result.Result != "0")
            {
                Log.Error(result.ErrorDesc);
                return Result.Failure(ProcessStepRequestTypeErrors.UpdateExecTimeFailure);
            }
            return result;
        }

        #endregion
    }
}