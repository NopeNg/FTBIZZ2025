using System.Collections.Concurrent;

namespace FTSvnWeb.Server.Base
{
    public static class TempTokenService
    {
        private static ConcurrentDictionary<string, (string sessionId, DateTimeOffset expiration)> _cache = new ConcurrentDictionary<string, (string sessionId, DateTimeOffset expiration)>();

        public static void AddToken(string oneTimeToken, string sessionId)
        {
            _cache[oneTimeToken] = (sessionId, DateTimeOffset.UtcNow.AddSeconds(2));
        }

        public static string? GetSessionId(string oneTimeToken)
        {
            if (_cache.TryGetValue(oneTimeToken, out var data))
            {
                if (DateTimeOffset.UtcNow < data.expiration)
                {
                    // Xóa token sau khi đã sử dụng
                    _cache.TryRemove(oneTimeToken, out _);
                    return data.sessionId;
                }
                // Xóa token nếu nó đã hết hạn
                _cache.TryRemove(oneTimeToken, out _);
            }
            return null;
        }
    }
}
