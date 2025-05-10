using GSOFTcore.gAMSPro.Sessions.Dto;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Web.Session
{
    public interface IPerRequestSessionCache
    {
        Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformationsAsync();
    }
}
