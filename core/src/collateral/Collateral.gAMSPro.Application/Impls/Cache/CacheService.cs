using System;
using System.Threading.Tasks;
using System.Threading;
using Newtonsoft.Json;
using Microsoft.Extensions.Caching.Distributed;
using System.Collections.Concurrent;
using System.Linq;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Hosting;
using Collateral.gAMSPro.Configuration;
using Collateral.gAMSPro.Consts;

namespace Collateral.gAMSPro.Cache
{
    public class CacheService : ICacheService
    {
        private bool _isEnable = false;
        private readonly string _prefix;
        private readonly IDistributedCache _cache;
        private static ConcurrentDictionary<string, bool> CacheKeys = new ConcurrentDictionary<string, bool>();
        private readonly IConfigurationRoot _appConfiguration;

        public CacheService(IDistributedCache cache, IHostingEnvironment env)
        {
            _appConfiguration = env.GetAppConfiguration();

            string environment = Environment.GetEnvironmentVariable(CollateralConsts.ASPNETCORE_ENVIRONMENT);
            string cachePrefix = _appConfiguration[CollateralConsts.REDIS_PREFIX];
            

            _cache = cache;
            _prefix = $"{{{environment}-{cachePrefix}}}:";

            bool.TryParse(_appConfiguration[CollateralConsts.REDIS_ENABLE], out _isEnable);
        }

        private string AddPrefix(string key)
        {
            return _prefix + key;
        }

        public async Task<T> GetAsync<T>(string key, CancellationToken cancellationToken = default)
        {
            if (!_isEnable)
            {
                return default;
            }

            cancellationToken.ThrowIfCancellationRequested();

            var cacheValue = await _cache.GetStringAsync(AddPrefix(key), cancellationToken);

            if (cacheValue != null)
            {
                // If the result was in the cache, deserialize it and return
                return JsonConvert.DeserializeObject<T>(cacheValue);
            }
            else
            {
                return default;
            }
        }

        public async Task SetAsync<T>(string key, T value, CancellationToken cancellationToken = default)
        {
            if (!_isEnable)
            {
                return;
            }
            var serializedValue = JsonConvert.SerializeObject(value);
            var options = new DistributedCacheEntryOptions().SetSlidingExpiration(TimeSpan.FromMinutes(5));
            await _cache.SetStringAsync(AddPrefix(key), serializedValue, options, cancellationToken);
            CacheKeys.TryAdd(AddPrefix(key), false);
        }

        public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
        {
            if (!_isEnable)
            {
                return;
            }
            await _cache.RemoveAsync(key, cancellationToken);
            CacheKeys.TryRemove(key, out bool _);
        }

        public async Task RemoveByPrefixAsync(string prefix, CancellationToken cancellationToken = default)
        {
            if (!_isEnable)
            {
                return;
            }
            await Task.WhenAll(
                CacheKeys
                    .Keys
                    .Where(k => k.StartsWith(_prefix + prefix))
                    .Select(k => RemoveAsync(k))
            );
        }
    }
}

