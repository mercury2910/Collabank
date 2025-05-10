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
using System.Threading.Tasks;
using static Collateral.gAMSPro.CoreModule.Consts.JobQueueConst;

namespace Collateral.gAMSPro.JobQueues
{
    [Queue("update_state")]
    public class UpdateStateJobs : AsyncBackgroundJob<UpdateStateJobsArgs>, ITransientDependency
    {
        private readonly IObjectMapper _objectMapper;
        protected IStoreProcedureProvider storeProcedureProvider;
        private readonly IUnitOfWorkManager _unitOfWorkManager;

        private IRepository<TSDB_PROCESS, int> _processRepository;
        private IRepository<TSDB_REQUEST, int> _requestRepository;

        public UpdateStateJobs(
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

        public override async Task ExecuteAsync(UpdateStateJobsArgs args)
        {
            switch (args.UpdateStateType)
            {
                case UpdateStateType.Request:
                    await UpdateProcessState(args.RequestId);
                    break;
            }
        }

        public async Task UpdateProcessState(int processId)
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                var process = await GetProcessById(processId);
                process.State = StateConsts.ACTIVE;
                await _processRepository.UpdateAsync(_objectMapper.Map<TSDB_PROCESS>(process));
                uow.Complete();
            }
        }


        private async Task<ProcessEntity> GetProcessById(int id)
        {
            using (var uow = _unitOfWorkManager.Begin())
            {
                var processEntity = await _processRepository.GetAsync(id);
                var processDto = _objectMapper.Map<ProcessEntity>(processEntity);
                uow.Complete();
                return processDto;
            }
        }
    }
}
