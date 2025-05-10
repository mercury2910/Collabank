using Abp.Application.Services.Dto;
using Abp.Authorization;
using Collateral.gAMSPro.Notifications.Dto;
using Collateral.gAMSPro.Utils;
using OneSignalApi.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Notifications
{
    [AbpAuthorize]
    public class NotificationAppService : gAMSProCollateralAppServiceBase, INotificationAppService
    {
        private INotificationService _notificationService;
        private IOneSignalService _oneSignalService;

        public NotificationAppService(
            INotificationService notificationService,
            IOneSignalService oneSignalService
        )
        {
            _notificationService = notificationService;
            _oneSignalService = oneSignalService;
        }

        #region Public Method
        public Task<User> CreateUserAsync(string externalId)
        {
            return _oneSignalService.CreateUserAsync(externalId);
        }

        public Task<InlineResponse201> CreateSubscriptionAsync(string externalId, CreateSubscriptionRequestBody subscription)
        {
            return _oneSignalService.CreateSubscriptionAsync(externalId, subscription);
        }

        public Task<User> GetUserAsync(string aliasId)
        {
            return _oneSignalService.GetUserAsync(aliasId);
        }

        public Task DeleteUserAsync(string aliasId)
        {
            return _oneSignalService.DeleteUserAsync(aliasId);
        }

        public Task<PagedResultDto<NotificationEntity>> GetNotificationListFilter(NotificationListFilterDto notificationFilter)
        {
            return _notificationService.GetNotificationListFilter(notificationFilter);
        }

        public Task<ResultDto> MarkAsReadNotification(List<string> ids)
        {
            return _notificationService.MarkAsReadNotification(ids);
        }
        #endregion
    }
}
            