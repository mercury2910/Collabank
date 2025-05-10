using Abp.Application.Services;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Redis
{
    public interface IRedisService : IApplicationService
    {
        Task<T> GetAsync<T>(string key, string prefix = "");
        Task SetAsync<T>(string key, T value, string prefix = "");
        Task RemoveAsync(string key, string prefix = "");
    }
}
