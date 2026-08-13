using ApiGateway.Services.Interface;
using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;

namespace ApiGateway.Services
{
    public class RedisCacheService : ICacheService
    {
        private readonly IDistributedCache _cache;
        private readonly IConnectionMultiplexer _multiplexer;

        public RedisCacheService(IDistributedCache cache,IConnectionMultiplexer multiplexer)
        {
            _cache = cache;
            _multiplexer = multiplexer;
        }
        public async Task<string?> GetAsync(string key)
        {
            return await _cache.GetStringAsync(key);
        }

        public async Task RemoveAsync(string key)
        {
            await _cache.RemoveAsync(key);
        }

        public async Task RemoveByPrefixAsync(string prefix)
        {
            var endPoints = _multiplexer.GetEndPoints();

            foreach(var end in endPoints)
            {
                var server = _multiplexer.GetServer(end);
                var keys = server.Keys(
                    pattern: $"{prefix}*");

                foreach (var key in keys)
                {
                    await _cache.RemoveAsync(key!);
                }

            }
        }

        public async Task SetAsync(string key, string value, TimeSpan expiration)
        {
            await _cache.SetStringAsync(key, value,new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration
            } );
        }
    }
}
