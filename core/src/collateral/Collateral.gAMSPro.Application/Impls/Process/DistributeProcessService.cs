using Abp.BackgroundJobs;
using Collateral.gAMSPro.Cache;
using Collateral.gAMSPro.Consts;
using Collateral.gAMSPro.Exceptions;
using Collateral.gAMSPro.Intfs.JobQueues;
using Collateral.gAMSPro.JobQueues;
using Collateral.gAMSPro.Requests;
using Collateral.gAMSPro.Utils;
using Core.gAMSPro.Consts;
using GSOFTcore.gAMSPro.Consts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static Collateral.gAMSPro.CoreModule.Consts.JobQueueConst;

namespace Collateral.gAMSPro.Process
{
    public class DistributeProcessService : gAMSProCollateralAppServiceBase, IDistributeProcessService
    {
        private readonly IRequestService _requestService;
        private readonly IBackgroundJobManager _backgroundJobManager;
        private readonly ICacheService _cacheService;
        private readonly IProcessService _processService;

        public DistributeProcessService(
            IRequestService requestService, 
            IBackgroundJobManager backgroundJobManager,
            ICacheService cacheService,
            IProcessService processService
        )
        {
            _requestService = requestService;
            _backgroundJobManager = backgroundJobManager;
            _cacheService = cacheService;
            _processService = processService;
        }

        public async Task<ResultDto> DistributeProcess(List<int> processIds)
        {
            var requests = await _requestService.GetRequestByProcessIds(processIds);
            foreach (var request in requests)
            {
                if (request.AuthStatus != ApproveStatusConsts.Approve)
                {
                    return Result.Failure(ProcessErrors.DistributeFailure);
                }
            }

            var processes = await _processService.GetProcessByIds(processIds);
            var tasks = new List<Task>();

            foreach (var process in processes)
            {
                if (process.IsDistributed || process.RecordStatus == RecordStatusConsts.Delete || process.ExecTime == null || process.RequiredCompletionTime == null || process.ExecTime < DateTime.Now)
                {
                    return Result.Failure(ProcessErrors.DistributeFailure);
                }

                tasks.Add(Task.Run(async () =>
                {
                    // Distribute process
                    await _backgroundJobManager.EnqueueAsync<DistributeProcessJobs, DistributeProcessJobsArgs>(
                        new DistributeProcessJobsArgs
                        {
                            ProcessId = process.Id,
                            DistributionType = DistributionType.DistributeProcess,
                        }
                    );

                    // Send notification to employee
                    await _backgroundJobManager.EnqueueAsync<SendNotificationJobs, SendNotificationJobsArgs>(
                        new SendNotificationJobsArgs
                        {
                            ProcessId = process.Id,
                            NotificationType = NotificationType.DistributeProcess
                        }
                    );

                    // Add time to check the expired
                    TimeSpan expiredPeriod = (TimeSpan)(process.RequiredCompletionTime - DateTime.Now);
                    await _backgroundJobManager.EnqueueAsync<ExpirationCheckJobs, ExpirationCheckJobsArgs>(
                        new ExpirationCheckJobsArgs
                        {
                            ProcessId = process.Id,
                            ExpirationCheckType = ExpirationCheckType.Process
                        }, BackgroundJobPriority.Normal, expiredPeriod
                    );

                    // Update when time to execute the process
                    TimeSpan delay = (TimeSpan)(process.ExecTime - DateTime.Now);
                    await _backgroundJobManager.EnqueueAsync<UpdateStateJobs, UpdateStateJobsArgs>(
                        new UpdateStateJobsArgs
                        {
                            ProcessId = process.Id,
                            UpdateStateType = UpdateStateType.Process
                        }, BackgroundJobPriority.Normal, delay
                    );

                    await _backgroundJobManager.EnqueueAsync<AutoProcessJobs, int>(process.Id);
                }));
            }

            await Task.WhenAll(tasks);

            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.PROCESS_REQUEST);

            return Result.Success();
        }


        public async Task<ResultDto> CancelDistributeProcess(List<int> processIds)
        {
            var processes = await _processService.GetProcessByIds(processIds);
            foreach (var process in processes)
            {
                if (process.IsCompleted || process.IsExpired || !process.IsDistributed || process.RecordStatus == RecordStatusConsts.Delete)
                {
                    return Result.Failure(ProcessErrors.CancelDistributeFailure);
                }
            }

            foreach (var process in processes)
            {
                await _backgroundJobManager.EnqueueAsync<DistributeProcessJobs, DistributeProcessJobsArgs>(
                    new DistributeProcessJobsArgs
                    {
                        ProcessId = process.Id,
                        DistributionType = DistributionType.CancelDistributeProcess,
                    }
                );

                await _backgroundJobManager.EnqueueAsync<SendNotificationJobs, SendNotificationJobsArgs>(
                    new SendNotificationJobsArgs
                    {
                        ProcessId = process.Id,
                        NotificationType = NotificationType.CancelDistributeProcess
                    }
                 );
            }

            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.PROCESS);

            return Result.Success();
        }
    }
}
