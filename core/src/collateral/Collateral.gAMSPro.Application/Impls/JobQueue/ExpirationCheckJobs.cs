using Abp.BackgroundJobs;
using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.ObjectMapping;
using Collateral.gAMSPro.Consts;
using Collateral.gAMSPro.Intfs.JobQueues;
using Collateral.gAMSPro.Models;
using Collateral.gAMSPro.Process.Dto;
using GSOFTcore.gAMSPro.ProcedureHelpers;
using Hangfire;
using System.Collections.Generic;
using System.Threading.Tasks;
using static Collateral.gAMSPro.CoreModule.Consts.JobQueueConst;

namespace Collateral.gAMSPro.JobQueues
{
    [Queue("expiration_check")]
    public class ExpirationCheckJobs : AsyncBackgroundJob<ExpirationCheckJobsArgs>, ITransientDependency
    {
        private readonly IObjectMapper _objectMapper;
        protected IStoreProcedureProvider storeProcedureProvider;
        private readonly IUnitOfWorkManager _unitOfWorkManager;

        private IRepository<TSDB_PROCESS, int> _processRepository;
        private IRepository<TSDB_REQUEST, int> _requestRepository;

        public ExpirationCheckJobs(
            IObjectMapper objectMapper,
            IRepository<TSDB_PROCESS, int> processRepository,
            IRepository<TSDB_REQUEST, int> requestRepository
        )
        {
            storeProcedureProvider = IocManager.Instance.Resolve<IStoreProcedureProvider>();
            _unitOfWorkManager = IocManager.Instance.Resolve<IUnitOfWorkManager>();
            _objectMapper = objectMapper;

            _processRepository = processRepository;
            _requestRepository = requestRepository;
        }

        public override async Task ExecuteAsync(ExpirationCheckJobsArgs args)
        {
            switch(args.ExpirationCheckType)
            {
                case ExpirationCheckType.Request:
                    await CheckRequestExpiration(args.RequestId);
                    break;
                case ExpirationCheckType.Process:
                    await CheckProcessExpiration(args.ProcessId);
                    break;
            }
        }

        public async Task CheckRequestExpiration(int reqId)
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                var isRequestCompleted = true;
                var request = await GetRequestEntityById(reqId);
                var processes = await GetProcessByReqId(reqId);

                foreach (var process in processes)
                {
                    if (!process.IsCompleted)
                    {
                        isRequestCompleted = false;
                        break;
                    }
                }
                request.IsCompleted = isRequestCompleted;
                await _requestRepository.UpdateAsync(request);
                uow.Complete();
            }
        }

        public async Task CheckProcessExpiration(int processId)
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                var process = await GetProcessById(processId);

                if (!process.IsCompleted)
                {
                    process.IsExpired = true;
                }
                await _processRepository.UpdateAsync(process);
                uow.Complete();
            }
        }

        private async Task<List<GetProcessDto>> GetProcessByReqId(int reqId)
        {
            var parameter = new { ReqId = reqId };

            // Get the data from the stored procedure
            var result = await storeProcedureProvider
                .GetDataFromStoredProcedure<GetProcessDto>(collateralStoreProcedureConsts.TSDB_PROCESS_ByReqId, parameter);

            return result;
        }

        private async Task<TSDB_REQUEST> GetRequestEntityById(int id)
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                var request = await _requestRepository.GetAsync(id);
                uow.Complete();
                return request;
            }
        }

        private async Task<TSDB_PROCESS> GetProcessById(int id)
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                var process = await _processRepository.GetAsync(id);
                uow.Complete();
                return process;
            }
        }
    }
}
