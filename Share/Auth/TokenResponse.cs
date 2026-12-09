using Share.Constants;

namespace Share.Auth
{
    public class TokenResponse
    {
        public int Id { get; set; } = 0;
        public string Msg { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public DateTime Expiry { get; set; } = new DateTime(1, 1, 1);
        public string UserInfo { get; set; } = string.Empty;
        public string IS_PORTAL { get; set; } = "IS_PORTAL";
        public SmartOTP? Totp { get; set; } = null;
        
    }
    public class TokenResult
    {
        public int Id { get; set; } = 0;
        public string Msg { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public DateTime Expiry { get; set; } = new DateTime(1, 1, 1);
        public string RefreshToken { get; set; } = string.Empty;
        

    }
}
