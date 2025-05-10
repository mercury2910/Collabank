using GSOFTcore.gAMSPro.Authorization.Users;
using System.Security.Claims;

namespace GSOFTcore.gAMSPro.Authorization.Impersonation
{
    public class UserAndIdentity
    {
        public User User { get; set; }

        public ClaimsIdentity Identity { get; set; }
		public string JwtToken { get; set; }

        public UserAndIdentity(User user, ClaimsIdentity identity)
        {
            User = user;
            Identity = identity;
        }
    }
}