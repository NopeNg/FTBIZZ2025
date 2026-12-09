using Share.Constants;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Auth
{
    public class Device_SessionModel
    {
        [JsonPropertyName("DEVICE_ID")]
        public string? DEVICE_ID { get; set; }
        [JsonPropertyName("DEVICE_NAME")]
        public string? DEVICE_NAME { get; set; }
        [JsonPropertyName("PLATFORM")]
        public string? PLATFORM { get; set; }
        [JsonPropertyName("OS_VERSION")]
        public string? OS_VERSION { get; set; }
        [JsonPropertyName("APP_VERSION")]
        public string? APP_VERSION { get; set; }
        [JsonPropertyName("USER_ID")]
        public string? USER_ID { get; set; }
        [JsonPropertyName("REFRESH_TOKEN")]
        public string? REFRESH_TOKEN { get; set; }
        [JsonPropertyName("REFRESH_TOKEN_EXPIRY_DATE")]
        public DateTime? REFRESH_TOKEN_EXPIRY_DATE { get; set; }
        [JsonPropertyName("FCM_TOKEN")]
        public string? FCM_TOKEN { get; set; }
        [JsonPropertyName("IP_ADDRESS")]
        public string? IP_ADDRESS { get; set; }
        
    }
}
