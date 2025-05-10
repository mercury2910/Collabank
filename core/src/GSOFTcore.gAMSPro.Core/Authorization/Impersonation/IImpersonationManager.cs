using Abp.Domain.Services;
using GSOFTcore.gAMSPro.Authorization.Users;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Authorization.Impersonation
{
    public interface IImpersonationManager : IDomainService
    {
        Task<UserAndIdentity> GetImpersonatedUserAndIdentity(string impersonationToken);

        Task<string> GetImpersonationToken(User user, int? tenantId, string jwtToken);

        //Task<string> GetBackToImpersonatorToken();
    }
}