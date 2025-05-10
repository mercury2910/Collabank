using GSOFTcore.gAMSPro.Authorization.Accounts.Dto;
using System.Collections.Generic;

namespace GSOFTcore.gAMSPro.Web.Models.TokenAuth
{
    public class AuthenticateResultModel
    {
        public string AccessToken { get; set; }

        public string EncryptedAccessToken { get; set; }

        public int ExpireInSeconds { get; set; }

        public bool ShouldResetPassword { get; set; }

        public string PasswordResetCode { get; set; }

        public long UserId { get; set; }

        public bool RequiresTwoFactorVerification { get; set; }

        public IList<string> TwoFactorAuthProviders { get; set; }

        public string TwoFactorRememberClientToken { get; set; }

        public string ReturnUrl { get; set; }

        public string RefreshToken { get; set; }
        public bool IsLoginNoPassword { get; set; }
        public ImpersonateOutput ImpersonateOutput { get; set; }

        public string Result { get; set; }
        public string ErrorDesc { get; set; }
    }
}