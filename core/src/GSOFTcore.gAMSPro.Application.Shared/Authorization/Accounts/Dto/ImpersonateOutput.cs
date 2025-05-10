namespace GSOFTcore.gAMSPro.Authorization.Accounts.Dto
{
    public class ImpersonateOutput
    {
        public string ImpersonationToken { get; set; }

        public string TenancyName { get; set; }
        public int? TenancyId { get; set; }
        public long UserId { get; set; }
    }
}