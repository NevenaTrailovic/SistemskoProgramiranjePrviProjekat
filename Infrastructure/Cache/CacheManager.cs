using PrviProjekat.Core.Entities;
using PrviProjekat.Infrastructure.Logging;

namespace PrviProjekat.Infrastructure.Cache
{
    public class CacheManager
    {
        private readonly int _ttlSeconds;

        private readonly Dictionary<string, CacheEntry> _cache = new();
        private readonly Dictionary<string, TaskCompletionSource<WeatherForecast>> _pendingRequests = new();
        private readonly object _lock = new();

        public CacheManager(int ttlSeconds = 300) 
        {
            _ttlSeconds = ttlSeconds;
        }

        public bool TryGet(string key, out WeatherForecast? value)
        {
            lock (_lock)
            {
                if (_cache.TryGetValue(key, out var entry))
                {
                    if (entry.IsExpired)
                    {
                        Logger.Log($"Keš stavka je istekla: {key}");
                        _cache.Remove(key);
                        value = null;
                        return false;
                    }

                    value = entry.Value;
                    return true;
                }

                value = null;
                return false;
            }
        }

        public void Add(string key, WeatherForecast value)
        {
            lock (_lock)
            {
                var entry = new CacheEntry(value, _ttlSeconds);
                _cache[key] = entry;
                Logger.Log($"Keš stavka dodana sa TTL od {_ttlSeconds}s: {key}");
            }
        }

        public async Task<WeatherForecast?> GetOrWaitForPendingAsync(string key)
        {
            lock (_lock)
            {
                if (_cache.TryGetValue(key, out var entry) && !entry.IsExpired)
                {
                    return entry.Value;
                }

                if (_pendingRequests.ContainsKey(key))
                {
                    Logger.Log($"Zahtev je već u toku za ključ: {key}. Čekanje...");
                    var tcs = _pendingRequests[key];
                    return tcs.Task.Result;
                }

                var newTcs = new TaskCompletionSource<WeatherForecast>();
                _pendingRequests[key] = newTcs;
                return null; 
            }
        }

        public void CompletePendingRequest(string key, WeatherForecast result)
        {
            lock (_lock)
            {
                if (_pendingRequests.TryGetValue(key, out var tcs))
                {
                    tcs.SetResult(result);
                    _pendingRequests.Remove(key);
                    Logger.Log($"Pending zahtev je završen: {key}");
                }
            }
        }

        public void FailPendingRequest(string key, Exception ex)
        {
            lock (_lock)
            {
                if (_pendingRequests.TryGetValue(key, out var tcs))
                {
                    tcs.SetException(ex);
                    _pendingRequests.Remove(key);
                    Logger.Log($"Pending zahtev je neuspešan: {key}");
                }
            }
        }
    }
}
