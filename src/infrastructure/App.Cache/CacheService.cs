using App.Application.Contracts.Caching;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System.Text.Json;

namespace App.Cache
{   
    public class CacheService : ICacheService
    {
        private readonly IConnectionMultiplexer _redisConnection;
        private readonly IDatabase _cache;
        private readonly ILogger<CacheService> _logger;
        
        public CacheService(IConnectionMultiplexer redisConnection, ILogger<CacheService> logger)
        {
            _redisConnection = redisConnection;
            _cache = redisConnection.GetDatabase();
            _logger = logger;
        }

        public async Task<T?> GetAsync<T>(string key)
        {
            ArgumentException.ThrowIfNullOrEmpty(key);

            try
            {
                var value = await _cache.StringGetAsync(key);
                
                if (!value.HasValue)
                {
                    _logger.LogDebug("Cache miss for key: {Key}", key);
                    return default;
                }

                _logger.LogDebug("Cache hit for key: {Key}", key);
                return JsonSerializer.Deserialize<T>(value.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting cache for key: {Key}", key);
                return default;
            }
        }

        public async Task RemoveAsync(string key)
        {
            ArgumentException.ThrowIfNullOrEmpty(key);

            try
            {
                await _cache.KeyDeleteAsync(key);
                _logger.LogDebug("Cache removed for key: {Key}", key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing cache for key: {Key}", key);
            }
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? timeSpan)
        {
            timeSpan = TimeSpan.FromMinutes(30);

            ArgumentException.ThrowIfNullOrEmpty(key);
            ArgumentNullException.ThrowIfNull(value);

            try
            {
                var serializedValue = JsonSerializer.Serialize(value);
                await _cache.StringSetAsync(key, serializedValue, (Expiration)timeSpan);

                _logger.LogDebug("Cache set for key: {Key} with expiration: {Expiration}",
                    key, timeSpan);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting cache for key: {Key}", key);
            }
        }

        public static string GenerateCacheKey(string prefix, params object[] parameters)
        {
            return $"{prefix}:{string.Join(":", parameters)}";
        }
    }
}
