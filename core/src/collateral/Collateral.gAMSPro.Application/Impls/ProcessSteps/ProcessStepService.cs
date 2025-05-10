using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Collateral.gAMSPro.ProcessSteps.Dto;
using Collateral.gAMSPro.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Domain.Entities;
using GSOFTcore.gAMSPro.Consts;
using Collateral.gAMSPro.Utils;
using Collateral.gAMSPro.Consts;
using Collateral.gAMSPro.Process.Dto;
using System.Text.Json;
using Abp.Runtime.Validation;
using Collateral.gAMSPro.Cache;
using Collateral.gAMSPro.Actions.Dto;
using System.Diagnostics;

namespace Collateral.gAMSPro.ProcessSteps
{
    [AbpAuthorize]
    public class ProcessStepService : gAMSProCollateralAppServiceBase, IProcessStepService
    {
        private IRepository<TSDB_PROCESS_STEP, int> _processStepRepository;
        private readonly ICacheService _cacheService;

        public ProcessStepService(
            IRepository<TSDB_PROCESS_STEP, int> processStepRepository,
            ICacheService cacheService
        )
        {
            _processStepRepository = processStepRepository;
            _cacheService = cacheService;
        }

        #region Public Method

        public async Task<ProcessStepEntity> GetProcessStepEntityById(int id)
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetProcessStepEntityByIdKey(id);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<ProcessStepEntity>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                var processStepEntity = await _processStepRepository.GetAsync(id) ?? throw new EntityNotFoundException($"No record found with Id:{id}");
                result = ObjectMapper.Map<ProcessStepEntity>(processStepEntity);

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task<GetProcessStepDto> GetProcessStepByProcessId(int processId)
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetProcessStepByProcessIdKey(processId);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<GetProcessStepDto>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                result = (await storeProcedureProvider
                    .GetDataFromStoredProcedure<GetProcessStepDto>(collateralStoreProcedureConsts.TSDB_PROCESS_STEP_ByProcessId, new
                    {
                        ProcessId = processId
                    })).FirstOrDefault();

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }
            
            return result;  
        }

        public async Task<ProcessStepEntity> GetProcessStepByProcessRequestTypeId(int processReqTypeId)
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetProcessStepByProcessRequestTypeIdKey(processReqTypeId);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<ProcessStepEntity>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                result = (await storeProcedureProvider
                    .GetDataFromStoredProcedure<ProcessStepEntity>(collateralStoreProcedureConsts.TSDB_PROCESS_STEP_ByProcessReqTypeId, new
                    {
                        ProcessReqTypeId = processReqTypeId
                    })).FirstOrDefault();

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }
            
            return result;
        }

        public async Task<ProcessStepDto> GetProcessStepById(int id)
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetProcessStepByIdKey(id);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<ProcessStepDto>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                result = (await storeProcedureProvider
                    .GetDataFromStoredProcedure<ProcessStepDto>(collateralStoreProcedureConsts.TSDB_PROCESS_STEP_ById, new
                    {
                        Id = id
                    })).FirstOrDefault();

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task<List<string>> GetProcessStepNameList()
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetProcessStepNameListKey();

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<List<string>>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                result = await _processStepRepository
                    .GetAll()
                    .AsNoTracking()
                    .Where(r => r.RecordStatus == "1" && r.AuthStatus == "A")
                    .Select(r => r.StepName)
                    .ToListAsync();

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task<PagedResultDto<ProcessStepDto>> GetProcessStepListFilter(ProcessStepFilterDto ProcessStepFilter)
        {
            // Serialize the filter and log it
            string filter = JsonSerializer.Serialize(ProcessStepFilter);
            Logger.Debug(filter);

            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetProcessStepListFilterKey(filter);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<PagedResultDto<ProcessStepDto>>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                var processSteps = await storeProcedureProvider
                    .GetDataFromStoredProcedure<ProcessStepDto>(collateralStoreProcedureConsts.TSDB_PROCESS_STEP_Search, ProcessStepFilter);

                result = new PagedResultDto<ProcessStepDto>
                {
                    TotalCount = processSteps.Any() ? processSteps.First().TotalCount : 0,
                    Items = processSteps
                };

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task<ResultDto> CreateProcessStep(CreateProcessStepDto input)
        {
            SetAuditForCreateDto(input);
            var processStepJson = new JsonDto { Json = JsonSerializer.Serialize(input) };

            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_PROCESS_STEP_Ins, processStepJson)).FirstOrDefault();

            if (result.Result != "0")
            {
                Logger.Error(result.ErrorDesc);
                throw new AbpValidationException();
            }

            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.PROCESS_STEP);
            return result;
        }

        public async Task<ResultDto> UpdateProcessStep(UpdateProcessStepDto input)
        {
            var processStep = await _processStepRepository.GetAsync(input.Id) ?? throw new EntityNotFoundException($"No record found with Id:{input.Id}"); ;

            ObjectMapper.Map(input, processStep);

            SetAuditForUpdate(processStep);
            await _processStepRepository.UpdateAsync(processStep);

            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.PROCESS_STEP);

            return new ResultDto()
            {
                Id = processStep.Id.ToString()
            };
        }

        public async Task<ResultDto> DeleteProcessStepById(int id)
        {
            var ProcessStep = await _processStepRepository.GetAsync(id) ?? throw new EntityNotFoundException($"No record found with Id:{id}"); ;
            SetAuditForDelete(ProcessStep);

            return new ResultDto()
            {
                Result = ProcessStep.RecordStatus
            };
        }

        public async Task<ResultDto> ApproveProcessStep(int id)
        {
            var ProcessStep = await _processStepRepository.GetAsync(id) ?? throw new EntityNotFoundException($"No record found with Id:{id}");

            if (ProcessStep.AuthStatus != ApproveStatusConsts.Approve)
            {
                SetAuditForApprove(ProcessStep);
                await _processStepRepository.UpdateAsync(ProcessStep);
                await _cacheService.RemoveByPrefixAsync(CacheKeysConst.PROCESS_STEP);
            }

            return new ResultDto()
            {
                Id = ProcessStep.Id.ToString()
            };
        }

        #endregion
    }
}
