using Abp.BackgroundJobs;
using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.ObjectMapping;
using Collateral.gAMSPro.Cache;
using Collateral.gAMSPro.Consts;
using Collateral.gAMSPro.Models;
using Collateral.gAMSPro.Process.Dto;
using Collateral.gAMSPro.ProcessSteps.Dto;
using Collateral.gAMSPro.RequestTypes.Dto;
using Collateral.gAMSPro.Utils;
using Core.gAMSPro.Consts;
using GSOFTcore.gAMSPro.ProcedureHelpers;
using Hangfire;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.JobQueues
{
    [Queue("distribute_process")]
    public class DistributeProcessJobs : AsyncBackgroundJob<DistributeProcessJobsArgs>, ITransientDependency
    {
        private readonly IObjectMapper _objectMapper;
        protected IStoreProcedureProvider storeProcedureProvider;
        private readonly IUnitOfWorkManager _unitOfWorkManager;

        private IRepository<TSDB_PROCESS, int> _processRepository;
        private IRepository<TSDB_REQUEST, int> _requestRepository;
        private IRepository<TSDB_REQUESTTYPE, int> _requestTypeRepository;

        private readonly ICacheService _cacheService;

        public DistributeProcessJobs(
            IObjectMapper objectMapper,
            IRepository<TSDB_PROCESS, int> processRepository,
            IRepository<TSDB_REQUESTTYPE, int> requestTypeRepository,
            IRepository<TSDB_REQUEST, int> requestRepository,
            ICacheService cacheService
        )
        {
            storeProcedureProvider = IocManager.Instance.Resolve<IStoreProcedureProvider>();
            _unitOfWorkManager = IocManager.Instance.Resolve<IUnitOfWorkManager>();
            _objectMapper = objectMapper;

            _processRepository = processRepository;
            _requestTypeRepository = requestTypeRepository;
            _requestRepository = requestRepository;

            _cacheService = cacheService;
        }

        public override async Task ExecuteAsync(DistributeProcessJobsArgs args)
        {
            var process = await GetProcessById(args.ProcessId);

            switch (args.DistributionType)
            {
                case DistributionType.DistributeProcess:
                    await DistributeProcess(process);
                    break;
                case DistributionType.CancelDistributeProcess:
                    await CancelDistributeProcess(process.Id);
                    break;
            }

            await UpdateRequestProgress(process.ReqId);
        }

        public async Task<ResultDto> DistributeProcess(TSDB_PROCESS process)
        {
            if (process.ExecTime > DateTime.Now.AddDays(1))
            {
                process.State = StateConsts.INCOMING;
            }
            else if (process.ExecTime?.Date == DateTime.Now.Date)
            {
                process.State = StateConsts.ACTIVE;
            }

            var requestType = await GetRequestTypeById(process.ReqTypeId);
            if (requestType.StepOrder.Any())
            {
                var initialReqTypeId = requestType.StepOrder.FirstOrDefault();
                var processStep = await GetProcessStepByProcessRequestTypeId(initialReqTypeId);
                process.ProgressId = processStep.Id;
                process.StatusId = processStep.InitialStatusId;
                process.IsDistributed = true;

                await UpdateProcess(process);
            }

            return Result.Success(process.Id);
        }

        public async Task<ResultDto> CancelDistributeProcess(int processId)
        {
            var result = (await storeProcedureProvider.GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_PROCESS_CancelDistribute, new
            {
                ProcessId = processId
            })).FirstOrDefault();
            return result;
        }

        private async Task<ResultDto> UpdateRequestProgress(int reqId)
        {
            var request = await GetRequestById(reqId);
            var processes = await GetProcessByReqId(reqId);

            // Filter the processes after execution time
            var filteredProcesses = processes
                .Where(process => process.RecordStatus != RecordStatusConsts.Delete)
                .OrderBy(process => process.ExecTime)
                .ToList();

            var sortedProcessIds = filteredProcesses
                .Select(process => process.Id)
                .ToList();

            var requestProgress = filteredProcesses
                .Where(process => process.IsCompleted == false && process.IsDistributed == true)
                .FirstOrDefault();

            // If no such process exists, assign it to the earliest distributed process else it will be null
            if (requestProgress == null)
            {
                requestProgress = filteredProcesses
                    .Where(process => process.IsDistributed == true)
                    .FirstOrDefault();
            }

            // If requestProgress is not null, assign its Id to request.ProgressId
            request.ReqTypeOrder = sortedProcessIds;
            request.ProgressId = requestProgress?.Id;
            request.IsDistributed = true;

            return await UpdateRequest(request);
        }



        #region Private method
        private async Task<TSDB_PROCESS> GetProcessById(int id)
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                var process = await _processRepository.GetAsync(id);
                uow.Complete();
                return process;
            }
        }

        public async Task<TSDB_REQUEST> GetRequestById(int id)
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                var request = await _requestRepository.GetAsync(id);
                uow.Complete();
                return request;
            }
        }

        public async Task<ResultDto> UpdateRequest(TSDB_REQUEST request)
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                await _requestRepository.UpdateAsync(request);
                uow.Complete();
                return Result.Success(request.Id);
            }
        }

        private async Task<ResultDto> UpdateProcess(TSDB_PROCESS process)
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                await _processRepository.UpdateAsync(process);
                uow.Complete();
                return Result.Success(process.Id);
            }
        }

        private async Task<RequestTypeEntity> GetRequestTypeById(int id)
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                // Generate a unique cache key for this request
                string cacheKey = CacheKeys.GetRequestTypeEntityByIdKey(id);

                // Try to get the result from the cache
                var result = await _cacheService.GetAsync<RequestTypeEntity>(cacheKey);

                if (result == null)
                {
                    // If the result was not in the cache, get it from the stored procedure
                    var requestType = await _requestTypeRepository.GetAsync(id);

                    result = _objectMapper.Map<RequestTypeEntity>(requestType);

                    // Store the result in the cache
                    await _cacheService.SetAsync(cacheKey, result);
                }

                uow.Complete();
                return result;
            }
        }

        private async Task<ProcessStepEntity> GetProcessStepByProcessRequestTypeId(int processReqTypeId)
        {
            using (var uow = _unitOfWorkManager.Begin())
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
      
                uow.Complete();
                return result;
            }
        }

        public async Task<List<GetProcessDto>> GetProcessByReqId(int reqId)
        {
            var parameter = new { ReqId = reqId };

            // Get the data from the stored procedure
            var result = await storeProcedureProvider
                .GetDataFromStoredProcedure<GetProcessDto>(collateralStoreProcedureConsts.TSDB_PROCESS_ByReqId, parameter);

            return result;
        }
        #endregion
    }
}
