using System.IO;
using System.Threading.Tasks;
using Collateral.gAMSPro.Consts;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using StackExchange.Redis;

namespace Collateral.gAMSPro.Redis
{
    public class RedisService: IRedisService
    {
        private ConnectionMultiplexer _redis;
        private IDatabase _db;

        public RedisService()
        {
            var appSettingsJson = JObject.Parse(File.ReadAllText(CollateralConsts.APP_SETTING));
            var redis = (JObject)appSettingsJson["Redis"];
            var connectionString = redis["Configuration"]?.Value<string>();

            _redis = ConnectionMultiplexer.Connect(connectionString);
            _db = _redis.GetDatabase();
        }

        public async Task<T> GetAsync<T>(string key, string prefix = "")
        {
            var cacheValue = await _db.StringGetAsync(prefix + key);

            if (cacheValue.HasValue)
            {
                // If the result was in the cache, deserialize it and return
                return JsonConvert.DeserializeObject<T>(cacheValue);
            }
            else
            {
                return default;
            }
        }

        public async Task SetAsync<T>(string key, T value, string prefix = "")
        {
            var serializedValue = JsonConvert.SerializeObject(value);
            await _db.StringSetAsync(prefix + key, serializedValue);
        }

        public async Task RemoveAsync(string key, string prefix = "")
        {
            await _db.KeyDeleteAsync(prefix + key);
        }
    }
}
