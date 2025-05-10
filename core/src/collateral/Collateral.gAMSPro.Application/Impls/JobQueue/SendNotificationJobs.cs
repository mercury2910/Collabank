using Abp.BackgroundJobs;
using Abp.Dependency;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.ObjectMapping;
using Collateral.gAMSPro.Cache;
using Collateral.gAMSPro.Consts;
using Collateral.gAMSPro.Employee.Dto;
using Collateral.gAMSPro.Exceptions;
using Collateral.gAMSPro.Models;
using Collateral.gAMSPro.Notifications;
using Collateral.gAMSPro.Notifications.Dto;
using Collateral.gAMSPro.Process.Dto;
using Collateral.gAMSPro.Requests.Dto;
using Collateral.gAMSPro.RequestTypes.Dto;
using Collateral.gAMSPro.Utils;
using GSOFTcore.gAMSPro.ProcedureHelpers;
using Hangfire;
using Newtonsoft.Json;
using Serilog;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.JobQueues
{
    [Queue("send_notification")]
    public class SendNotificationJobs : AsyncBackgroundJob<SendNotificationJobsArgs>, ITransientDependency
    {
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IObjectMapper _objectMapper;
        protected IStoreProcedureProvider storeProcedureProvider;

        private IRepository<TSDB_PROCESS, int> _processRepository;
        private IRepository<TSDB_EMPLOYEE, int> _employeeRepository;
        private IRepository<TSDB_REQUESTTYPE, int> _requestTypeRepository;

        private readonly ICacheService _cacheService;
        private readonly IOneSignalService _oneSignalService;

        public SendNotificationJobs(
            IObjectMapper objectMapper,
            IRepository<TSDB_PROCESS, int> processRepository,
            IRepository<TSDB_EMPLOYEE, int> employeeRepository,
            IRepository<TSDB_REQUESTTYPE, int> requestTypeRepository,
            ICacheService cacheService,
            IOneSignalService oneSignalService
        )
        {
            _objectMapper = objectMapper;
            storeProcedureProvider = IocManager.Instance.Resolve<IStoreProcedureProvider>();
            _unitOfWorkManager = IocManager.Instance.Resolve<IUnitOfWorkManager>();

            _processRepository = processRepository;
            _employeeRepository = employeeRepository;
            _requestTypeRepository = requestTypeRepository;

            _cacheService = cacheService;
            _oneSignalService = oneSignalService;
        }

        public override async Task ExecuteAsync(SendNotificationJobsArgs args)
        {
            await SendNotification(args.ProcessId, args.NotificationType);
        }

        #region Public Method
        public async Task SendNotification(int processId, NotificationType notificationType)
        {
            var process = await GetProcessById(processId);
            var oneSignalId = await _oneSignalService.GetOneSignalId(process.Username);

            var newRequestNotification = new RequestNotificationTemplateDto()
            {
                ReqCode = process.ReqCode,
                ReqTypeName = process.ReqTypeName,
                StatusRack = process.StatusRack,
                ExternalIds = new List<string>() { process.Username },
                NotificationType = notificationType,
            };

            var notificationTemplate = _oneSignalService.CreateNotificationsTemplate(newRequestNotification);
            var createdNotification = await _oneSignalService.CreateNotificationAsync(notificationTemplate);

            var notifications = new CreateNotificationDto()
            {
                OneSignalId = oneSignalId,
                OneSignalNotificationId = createdNotification.Id,
                Heading = JsonConvert.SerializeObject(notificationTemplate.Headings),
                Content = JsonConvert.SerializeObject(notificationTemplate.Contents),
                IsRead = false
            };

            await CreateNotifications(new List<CreateNotificationDto>() { notifications });
        }
        #endregion

        #region Private Mehod
        private async Task<GetProcessDto> GetProcessById(int processId)
        {
            var parameter = new { Id = processId };

            // Get the data from the stored procedure
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<GetProcessDto>(collateralStoreProcedureConsts.TSDB_PROCESS_ById, parameter)).FirstOrDefault();

            return result;
        }

        private async Task<ResultDto> CreateNotifications(List<CreateNotificationDto> inputs)
        {
            var notificationsJson = new JsonDto { Json = System.Text.Json.JsonSerializer.Serialize(inputs) };

            var result = (await storeProcedureProvider.GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_NOTIFICATION_Ins, notificationsJson)).FirstOrDefault();

            if (result.Result != "0")
            {
                Log.Error("Thees notifications with input: {@CreateNotificationInput} can not create. Error: {@Error}", inputs, result.ErrorDesc);
                return Result.Failure(NotificationErrors.InsertFailure);
            }

            return result;
        }
        #endregion
    }
}