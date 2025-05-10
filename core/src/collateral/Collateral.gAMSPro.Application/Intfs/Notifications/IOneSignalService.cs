using Abp.Application.Services;
using Collateral.gAMSPro.Notifications.Dto;
using OneSignalApi.Model;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Notifications
{
    public interface IOneSignalService: IApplicationService
    {
        Task<User> CreateUserAsync(string externalId);
        Task<CreateNotificationSuccessResponse> CreateNotificationAsync(Notification input);
        Task<InlineResponse201> CreateSubscriptionAsync(string externalId, CreateSubscriptionRequestBody subscription);
        Task<User> GetUserAsync(string aliasId);
        Task<string> GetOneSignalId(string username);
        Task DeleteUserAsync(string aliasId);
        Notification CreateNotificationsTemplate(RequestNotificationTemplateDto input);
    }
}
