using ApiGateway.Services.Interface;
using StackExchange.Redis;

namespace ApiGateway.Services
{
    public class RedisDistributedLockService : IDistributedLockService
    {
        private readonly IConnectionMultiplexer _redis;

        public RedisDistributedLockService(IConnectionMultiplexer redis)
        {
            _redis = redis;
        }
        public async Task<string?> AcquireLockAsync(string key, TimeSpan expiration)
        {
            var database = _redis.GetDatabase();

            var lockValue = Guid.NewGuid().ToString();

            var acquired = await database.StringSetAsync(
               key,
               lockValue,
               expiration,
               When.NotExists);

            if (!acquired)
            {
                return null;
            }

            return lockValue;
        }

        public async Task ReleaseLockAsync(string key, string lockValue)
        {
            var database = _redis.GetDatabase();
            
            var currentValue = await database.StringGetAsync(key);

            if (currentValue == lockValue)
            {
                await database.KeyDeleteAsync(key);
            }
        }
    }
}
