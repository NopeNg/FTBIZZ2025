namespace Share.Utilities
{
    public class PushRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public List<PushDevice> Devices { get; set; } = new();
        
    }
    public class PushDevice
    {
        public string Fid { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public string DeepLink { get; set; } = string.Empty;
        public Dictionary<string, string>? Data { get; set; }
    }

    public class PushNotify
    {
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public string DeepLink { get; set; } = string.Empty;
        public List<string> Tokens { get; set; } = new();
        public List<string> Fids { get; set; } = new();
        public Dictionary<string, string>? Data { get; set; }
    }
    public class PushToken
    {
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public string Fid { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public string DeepLink { get; set; } = string.Empty;
        public Dictionary<string, string>? Data { get; set; }
    }

    public class PushResultToken
    {
        public int TotalDevices { get; set; }
        public int SuccessCount { get; set; }
        public int FailureCount { get; set; }
        public int InvalidTokenCount { get; set; }
        public List<string>? InvalidTokens { get; set; }
        public int FailedTokenCount { get; set; }
        public List<object>? FailedTokens { get; set; }
    }
    public class PushResultFid
    {
        public int TotalDevices { get; set; }
        public int SuccessCount { get; set; }
        public int FailureCount { get; set; }
        public int InvalidFidCount { get; set; }
        public List<string>? InvalidFids { get; set; }
        public int FailedFidCount { get; set; }
        public List<object>? FailedFids { get; set; }
    }
}
