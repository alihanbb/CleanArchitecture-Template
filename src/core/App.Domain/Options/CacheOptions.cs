namespace App.Application.Options
{
    public class CacheOptions
    {
        public const string Key = "CacheOptions";

        public int DefaultExpirationMinutes { get; set; } = 5;
        public int ProductCacheExpirationMinutes { get; set; } = 5;
    }
}
