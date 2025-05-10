using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Notifications.Dto;
using Collateral.gAMSPro.Utils;
using OneSignalApi.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Notifications
{
    public interface INotificationAppService : IApplicationService
    {
        Task<User> CreateUserAsync(string externalId);
        Task<InlineResponse201> CreateSubscriptionAsync(string externalId, CreateSubscriptionRequestBody subscription);
        Task<User> GetUserAsync(string aliasId);
        Task DeleteUserAsync(string aliasId);
        Task<PagedResultDto<NotificationEntity>> GetNotificationListFilter(NotificationListFilterDto notificationFilter);
        Task<ResultDto> MarkAsReadNotification(List<string> ids);
    }
}
