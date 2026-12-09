using FTSvnWeb.Server.Base.Scoped;
using Newtonsoft.Json.Linq;
using System.Collections.Concurrent;

namespace FTSvnWeb.Server.Base.Singleton
{
    public class ServerManager : IServerManager
    {
        private readonly ConcurrentDictionary<string, (string Token, DateTime Expiry, string UserId, int minutes)> _tokenStore = new();
        private readonly ConcurrentDictionary<string, (ConcurrentDictionary<string, string> Ids, string Data)> _userStore = new();

        public async Task SetTokenAsync(string sessionId, string token, string userId, string data, int minutes = 30)
        {
            _tokenStore[sessionId] = (token, DateTime.UtcNow.AddMinutes(minutes), userId, minutes);
            await SetUserAsync(userId, sessionId, data);
        }
        public async Task SetTokenAsync(string sessionId, string token, string userId, string data, DateTime Expiry)
        {
            _tokenStore[sessionId] = (token, Expiry, userId, 0);
            await SetUserAsync(userId, sessionId, data);
        }

        public Task<string> GetTokenAsync(string sessionId)
        {
            if (_tokenStore.TryGetValue(sessionId, out var entry) && entry.Expiry > DateTime.UtcNow)
            {
                // Cập nhật gia hạn thời gian hết hạn nếu cần thì mở ra AddOrUpdate (tương tự SlidingExpiration)
                //_tokenStore.AddOrUpdate(sessionId, entry, (key, oldValue) => (oldValue.Token, DateTime.UtcNow.AddMinutes(oldValue.minutes), oldValue.minutes));
                return Task.FromResult(entry.Token);
            }

            // Xóa token nếu đã hết hạn
            _tokenStore.TryRemove(sessionId, out _);
            return Task.FromResult(string.Empty);
        }
        public Task<(string Token, DateTime Expiry, string UserId)> GetTokenValueAsync(string sessionId)
        {
            if (_tokenStore.TryGetValue(sessionId, out var entry))
            {
                if (entry.Expiry > DateTime.UtcNow)
                {
                    // The token is valid, so return its value.
                    return Task.FromResult((entry.Token, entry.Expiry, entry.UserId));
                }
                else
                {
                    // The token has expired; remove it from the store.
                    _tokenStore.TryRemove(sessionId, out _);
                }
            }

            // The token was not found or was expired.
            // Return an empty or default value to indicate this.
            return Task.FromResult<(string Token, DateTime Expiry, string UserId)>(default);
        }

        public async Task RemoveTokenAsync(string sessionId, string userId)
        {
            if (!string.IsNullOrEmpty(sessionId))
            {
                // Remove the token from the token store.
                _tokenStore.TryRemove(sessionId, out _);

                // Await the asynchronous operation to clear the user session.
                await ClearUserSessionAsync(userId, sessionId);
            }
        }
        public Task<string> GetUserDataAsync(string userId)
        {
            // Sử dụng TryGetValue để lấy dữ liệu một cách an toàn
            if (_userStore.TryGetValue(userId, out var userEntry))
            {
                // Trả về Data nếu tìm thấy
                return Task.FromResult(userEntry.Data);
            }

            // Trả về chuỗi rỗng nếu không tìm thấy userId
            return Task.FromResult(string.Empty);
        }
        public Task SetUserAsync(string userId, string sessionId, string data)
        {
            _userStore.AddOrUpdate(
                userId,
                // addValueFactory: If the key doesn't exist, create a new entry
                (key) =>
                {
                    var ids = new ConcurrentDictionary<string, string>();
                    ids.TryAdd(sessionId, sessionId);
                    return (ids, data);
                },
                // updateValueFactory: If the key exists, update the existing entry
                (key, existingEntry) =>
                {
                    // Create a new tuple with the updated Ids and Data
                    var updatedIds = existingEntry.Ids;
                    updatedIds.TryAdd(sessionId, sessionId);

                    // You must check if the new data is empty before overwriting the existing data
                    string updatedData = string.IsNullOrEmpty(existingEntry.Data) ? data : existingEntry.Data;
                    if (!string.IsNullOrEmpty(data))
                    {
                        updatedData = data;
                    }

                    return (updatedIds, updatedData);
                }
            );
            return Task.CompletedTask;
        }
        public Task ClearUserSessionAsync(string userId, string sessionId)
        {
            // Cố gắng cập nhật từ điển bằng một hoạt động nguyên tử.
            _userStore.AddOrUpdate(
                userId,
                // addValueFactory: Không nên chạy trong ngữ cảnh này.
                (key) => (new ConcurrentDictionary<string, string>(), string.Empty),
                // updateValueFactory: Đây là logic an toàn cho luồng.
                (key, existingEntry) =>
                {
                    // Xóa sessionId khỏi từ điển lồng một cách nguyên tử.
                    existingEntry.Ids.TryRemove(sessionId, out _);

                    // Trả về entry hiện tại để cập nhật từ điển.
                    return existingEntry;
                }
            );

            // Sau khi cập nhật, kiểm tra và xóa mục người dùng nếu từ điển Ids trống.
            if (_userStore.TryGetValue(userId, out var finalEntry) && finalEntry.Ids.IsEmpty)
            {
                _userStore.TryRemove(userId, out _);
            }

            return Task.CompletedTask;
        }

    }
}
