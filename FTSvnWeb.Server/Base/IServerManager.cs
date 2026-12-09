namespace FTSvnWeb.Server.Base
{
    public interface IServerManager
    {
        Task SetTokenAsync(string sessionId, string token, string userId, string data, int minutes = 30);
        Task SetTokenAsync(string sessionId, string token, string userId, string data, DateTime Expires);
        Task<string> GetTokenAsync(string sessionId);
        Task<(string Token, DateTime Expiry, string UserId)> GetTokenValueAsync(string sessionId);
        Task RemoveTokenAsync(string sessionId, string userId);
        Task<string> GetUserDataAsync(string userId);
    }
}
