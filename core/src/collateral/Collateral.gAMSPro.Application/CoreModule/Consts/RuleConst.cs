namespace Collateral.gAMSPro.Consts
{
    public static class WorkflowNameConsts
    {
        public const string POST_PROCESS = "Xử lý sau hệ thống";
    }

    public static class RuleParameterConsts
    {
        public const string POST_PROCESS_PARAMETER = "matchingStepAction";
    }

    public static class RuleConsts
    {
        public const string JSON_RULE = "rules.json";
        public const string APP_SETTING = "appsettings.json";
    }

    public static class RuleNameConsts
    {
        public const string STATUS_CHANGE = "Cập nhật trạng thái";
        public const string STEP_CHANGE = "Chuyển bước";
        public const string INFO_CHANGE = "Thay đổi thông tin";
        public const string PROCESS_COMPLETION = "Kết thúc loại yêu cầu";
        public const string FINISH = "Kết thúc yêu cầu";
        public const string RE_DISTRIBUTE = "Cần điều phối lại";
    }
}
