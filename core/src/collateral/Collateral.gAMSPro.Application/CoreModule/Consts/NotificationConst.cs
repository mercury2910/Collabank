using Collateral.gAMSPro.Notifications.Dto;
using OneSignalApi.Model;
using System.Collections.Generic;

namespace Collateral.gAMSPro.Consts
{
    public static class NotificationConsts
    {
        public const string LANGUAGE = "vi";
        public const string TIMEZONE_ID = "Asia/Ho_Chi_Minh";
        public const string COUNTRY = "VN";
    }

    public enum NotificationType
    {
        DistributeProcess,
        CancelDistributeProcess
    }

    public static class AliasLableConsts
    {
        public const string EXTERNAL_ID = "external_id";
        public const string ONESIGNAL_ID = "onesignal_id";
    }

    public static class TranslationDictionary
    {
        public static Dictionary<string, (string Vi, string En)> ReqTypeNameDict = new Dictionary<string, (string, string)>
        {
            {"Công chứng", ("Công chứng", "Notarization")},
            {"Xuất mượn (Sao y)", ("Xuất mượn (Sao y)", "Export for borrowing (Certified copy)")},
            {"Xuất trả Đơn vị Kinh doanh", ("Xuất trả Đơn vị Kinh doanh", "Return to Business Unit")},
            {"Đăng ký Giao dịch Bảo đảm", ("Đăng ký Giao dịch Bảo đảm", "Registration of Secured Transactions")},
            {"Phong tỏa Tài sản Bảo đảm", ("Phong tỏa Tài sản Bảo đảm", "Seizure of Secured Assets")},
        };

        public static Dictionary<string, (string Vi, string En)> StatusRackDict = new Dictionary<string, (string, string)>
        {
            {"Ðang chờ tiếp nhận", ("Ðang chờ tiếp nhận", "Awaiting receipt")},
            {"Chờ xử lý", ("Chờ xử lý", "Awaiting processing")},
            {"Ðang xử lý", ("Ðang xử lý", "Awaiting processing")},
            {"Ðã hoàn tất xử lý", ("Ðã hoàn tất xử lý", "Processing completed")},
            {"Ðang chờ xác nhận", ("Ðang chờ xác nhận", "Awaiting confirmation")},
            {"Ðã từ chối xử lý", ("Ðã từ chối xử lý", "Processing rejected")},
        };
    }


    public static class NotificationTemplate
    {
        public static Notification DistributeProcess(RequestNotificationTemplateDto input)
        {
            var reqTypeNameTranslation = TranslationDictionary.ReqTypeNameDict.ContainsKey(input.ReqTypeName)
                ? TranslationDictionary.ReqTypeNameDict[input.ReqTypeName]
                : (Vi: input.ReqTypeName, En: "Unknown");

            var statusRackTranslation = TranslationDictionary.StatusRackDict.ContainsKey(input.StatusRack)
                ? TranslationDictionary.StatusRackDict[input.StatusRack]
                : (Vi: input.StatusRack, En: "Unknown");

            var notification = new Notification(appId: input.OneSignalAppId)
            {
                AppId = input.OneSignalAppId,
                Headings = new StringMap
                {
                    Vi = "Yêu cầu mới cần thực hiện",
                    En = "New request pending execution"
                },
                Contents = new StringMap
                {
                    Vi = $"Chúng tôi muốn thông báo rằng có một yêu cầu {reqTypeNameTranslation.Vi} (mới) mã {input.ReqCode} ở trạng thái {statusRackTranslation.Vi} đã được gửi và đang chờ bạn thực hiện.",
                    En = $"We would like to inform you that a new {reqTypeNameTranslation.En} request, whose code is {input.ReqCode}, in {statusRackTranslation.En} status has been submitted and is awaiting your action"
                },
                TargetChannel = Notification.TargetChannelEnum.Push,
                IncludeExternalUserIds = input.ExternalIds,
            };

            return notification;
        }

        public static Notification CancelDistributeProcess(RequestNotificationTemplateDto input)
        {
            var reqTypeNameTranslation = TranslationDictionary.ReqTypeNameDict.ContainsKey(input.ReqTypeName)
                ? TranslationDictionary.ReqTypeNameDict[input.ReqTypeName]
                : (Vi: input.ReqTypeName, En: "Unknown");

            var statusRackTranslation = TranslationDictionary.StatusRackDict.ContainsKey(input.StatusRack)
                ? TranslationDictionary.StatusRackDict[input.StatusRack]
                : (Vi: input.StatusRack, En: "Unknown");

            var notification = new Notification(appId: input.OneSignalAppId)
            {
                AppId = input.OneSignalAppId,
                Headings = new StringMap
                {
                    Vi = "Yêu cầu bị hủy",
                    En = "Request is canceled"
                },
                Contents = new StringMap
                {
                    Vi = $"Chúng tôi muốn thông báo rằng yêu cầu {reqTypeNameTranslation.Vi} mã {input.ReqCode} ở trạng thái {statusRackTranslation.Vi} đã bị hủy.",
                    En = $"We would like to inform you that the {reqTypeNameTranslation.En} request, whose code is {input.ReqCode}, in {statusRackTranslation.En} status has been canceled."
                },
                TargetChannel = Notification.TargetChannelEnum.Push,
                IncludeExternalUserIds = input.ExternalIds,
            };

            return notification;
        }
    }
}
