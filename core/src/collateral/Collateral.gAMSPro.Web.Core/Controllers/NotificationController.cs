using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Collateral.gAMSPro.Notifications;
using OneSignalApi.Model;
using Collateral.gAMSPro.Notifications.Dto;
using System.Collections.Generic;
using Collateral.gAMSPro.Utils;
using Abp.Application.Services.Dto;

namespace Collateral.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]

    public class NotificationController : CollateralControllerBase
    {
        private readonly INotificationAppService _notificationAppService;
        public NotificationController(INotificationAppService notificationAppService)
        {
            _notificationAppService = notificationAppService;
        }

        [HttpPost]
        public Task<User> CreateUserAsync([FromBody]string externalId)
        {
            return _notificationAppService.CreateUserAsync(externalId);
        }

        [HttpPost]
        public Task<InlineResponse201> CreateSubscriptionAsync([FromBody] CreateSubscriptionDto input)
        {
            return _notificationAppService.CreateSubscriptionAsync(input.ExternalId, input.Subscription);
        }

        [HttpGet]
        public Task<User> GetUser(string externalId)
        {
            return _notificationAppService.GetUserAsync(externalId);
        }

        [HttpDelete]
        public Task DeleteUser(string externalId)
        {
            return _notificationAppService.DeleteUserAsync(externalId);
        }

        [HttpGet]
        public Task<PagedResultDto<NotificationEntity>> GetNotificationListFilter(NotificationListFilterDto notificationFilter)
        {
            return _notificationAppService.GetNotificationListFilter(notificationFilter);
        }

        [HttpPatch]
        public Task<ResultDto> MarkAsReadNotification(List<string> ids)
        {
            return _notificationAppService.MarkAsReadNotification(ids);
        }

    }
}