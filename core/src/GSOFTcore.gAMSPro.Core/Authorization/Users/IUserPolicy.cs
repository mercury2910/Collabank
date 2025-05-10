using Abp.Domain.Policies;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Authorization.Users
{
    public interface IUserPolicy : IPolicy
    {
        Task CheckMaxUserCountAsync(int tenantId);
    }
}
