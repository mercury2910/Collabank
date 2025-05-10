using Abp.Application.Services;
using System.Threading;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Cache
{
    public interface ICacheService: IApplicationService
    {
        Task<T> GetAsync<T>(string key, CancellationToken cancellationToken = default);
        Task SetAsync<T>(string key, T value, CancellationToken cancellationToken = default);
        Task RemoveAsync(string key, CancellationToken cancellationToken = default);
        Task RemoveByPrefixAsync(string prefix, CancellationToken cancellationToken = default);
    }
}
