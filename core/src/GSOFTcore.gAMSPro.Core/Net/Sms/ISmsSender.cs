using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Identity
{
    public interface ISmsSender
    {
        Task SendAsync(string number, string message);
    }
}