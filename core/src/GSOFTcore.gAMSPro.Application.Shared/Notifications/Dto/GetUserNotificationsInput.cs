using Abp.Notifications;
using GSOFTcore.gAMSPro.Dto;

namespace GSOFTcore.gAMSPro.Notifications.Dto
{
    public class GetUserNotificationsInput : PagedInputDto
    {
        public UserNotificationState? State { get; set; }
    }
}