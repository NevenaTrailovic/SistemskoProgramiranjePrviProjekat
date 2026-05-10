using PrviProjekat.Core.Entities;

namespace PrviProjekat.Infrastructure.Cache
{
    public class CacheEntry
    {
        public WeatherForecast Value { get; set; }
        public DateTime ExpirationTime { get; set; }

        public bool IsExpired => DateTime.UtcNow > ExpirationTime;

        public CacheEntry(WeatherForecast value, int ttlSeconds)
        {
            Value = value;
            ExpirationTime = DateTime.UtcNow.AddSeconds(ttlSeconds);
        }
    }
}
