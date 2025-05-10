using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Notifications.Dto;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Notifications
{
    public interface INotificationService : IApplicationService
    {
        Task<ResultDto> CreateNotifications(List<CreateNotificationDto> inputs);
        Task<PagedResultDto<NotificationEntity>> GetNotificationListFilter(NotificationListFilterDto notificationFilter);
        Task<ResultDto> MarkAsReadNotification(List<string> ids);
    }
}
