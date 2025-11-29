using App.Application.Contracts.Caching;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace App.Cache
{
    public static class RedisExtention
    {
        private const string RedisConnectionStringName = "Redis";
        private const int DefaultConnectionTimeout = 5000;
        private const int DefaultSyncTimeout = 5000;

        public static IServiceCollection AddRedisCache(
            this IServiceCollection services, 
            IConfiguration configuration)
        {
            var connectionString = GetRedisConnectionString(configuration);
            var redisConnection = CreateRedisConnection(connectionString);

            services.AddSingleton<IConnectionMultiplexer>(redisConnection);
            services.AddSingleton<ICacheService, CacheService>();

            return services;
        }

        private static string GetRedisConnectionString(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString(RedisConnectionStringName);

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    $"Redis connection string '{RedisConnectionStringName}' is not configured.");
            }

            return connectionString;
        }

        private static IConnectionMultiplexer CreateRedisConnection(string connectionString)
        {
            var options = BuildConnectionOptions(connectionString);
            
            try
            {
                var connection = ConnectionMultiplexer.Connect(options);
                return connection;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Failed to connect to Redis. Connection string: {connectionString}", ex);
            }
        }

        private static ConfigurationOptions BuildConnectionOptions(string connectionString)
        {
            var options = ConfigurationOptions.Parse(connectionString);
            
            options.AbortOnConnectFail = false;
            options.ConnectTimeout = DefaultConnectionTimeout;
            options.SyncTimeout = DefaultSyncTimeout;
            options.ConnectRetry = 3;

            return options;
        }
    }
}
