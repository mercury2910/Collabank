using Abp.Application.Services;
using GSOFTcore.gAMSPro.Sessions.Dto;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Sessions
{
    public interface ISessionAppService : IApplicationService
    {
        Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformations();

        Task<UpdateUserSignInTokenOutput> UpdateUserSignInToken();
    }
}
