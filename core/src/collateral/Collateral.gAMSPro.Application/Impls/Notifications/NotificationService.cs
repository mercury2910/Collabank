using Collateral.gAMSPro.Consts;
using System.Threading.Tasks;
using Collateral.gAMSPro.Notifications.Dto;
using System.Collections.Generic;
using Collateral.gAMSPro.Models;
using Collateral.gAMSPro.Utils;
using Abp.Domain.Repositories;
using Collateral.gAMSPro.Process.Dto;
using Abp.Application.Services.Dto;
using System.Linq;
using Serilog;
using Collateral.gAMSPro.Exceptions;
using Collateral.gAMSPro.Cache;

namespace Collateral.gAMSPro.Notifications
{
    public class NotificationService : gAMSProCollateralAppServiceBase, INotificationService
    {
        private IRepository<TSDB_NOTIFICATION, int> _notificationRepository;
        private readonly ICacheService _cacheService;

        public NotificationService(
            IRepository<TSDB_NOTIFICATION, int> notificationRepository,
            ICacheService cacheService
        )
        {
            _notificationRepository = notificationRepository;
            _cacheService = cacheService;
        }

        #region Notification
        public async Task<ResultDto> CreateNotifications(List<CreateNotificationDto> inputs)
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

        public async Task<PagedResultDto<NotificationEntity>> GetNotificationListFilter(NotificationListFilterDto notificationFilter)
        {
            // Get the data from the stored procedure
            var result = await storeProcedureProvider
                .GetDataFromStoredProcedure<NotificationEntity>(collateralStoreProcedureConsts.TSDB_NOTIFICATION_Search, notificationFilter);

            return new PagedResultDto<NotificationEntity>
            {
                TotalCount = result.Any() ? result.First().TotalCount : 0,
                Items = result
            };
        }

        public async Task<ResultDto> MarkAsReadNotification(List<string> ids)
        {
            var notificationJson = new JsonDto()
            {
                Json = System.Text.Json.JsonSerializer.Serialize(ids)
            };

            await storeProcedureProvider
                .GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_NOTIFICATION_MarkAsRead, notificationJson);

            return Result.Success();
        }
        #endregion
    }
}
