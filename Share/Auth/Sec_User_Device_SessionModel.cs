using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Auth
{
    public class Sec_User_Device_SessionModel
    {
        [Key][JsonPropertyName("PR_KEY")]
        public Guid PR_KEY { get; set; }
        [JsonPropertyName("USER_ID")]
        public string USER_ID { get; set; } = string.Empty;
        [JsonPropertyName("DEVICE_ID")]
        public string DEVICE_ID { get; set; } = string.Empty;
        [JsonPropertyName("TOTP_SECRET")]
        public string TOTP_SECRET { get; set; } = string.Empty;
        [JsonPropertyName("FCM_TOKEN")]
        public string FCM_TOKEN { get; set; } = string.Empty;
        [JsonPropertyName("REFRESH_TOKEN")]
        public string REFRESH_TOKEN { get; set; } = string.Empty;
        [JsonPropertyName("REFRESH_TOKEN_EXPIRY_DATE")]
        public DateTime? REFRESH_TOKEN_EXPIRY_DATE { get; set; }
        [JsonPropertyName("IS_STATE")]
        public bool IS_STATE { get; set; }
        [JsonPropertyName("IP_ADDRESS")]
        public string IP_ADDRESS { get; set; } = string.Empty;
        [JsonPropertyName("LAST_LOGIN_DATE")]
        public DateTime LAST_LOGIN_DATE { get; set; }
        [JsonPropertyName("LAST_ACCESS_DATE")]
        public DateTime? LAST_ACCESS_DATE { get; set; }
        [JsonPropertyName("LAST_LOGOUT_DATE")]
        public DateTime? LAST_LOGOUT_DATE { get; set; }
        [JsonPropertyName("APP_PIN")]
        public string APP_PIN { get; set; } = string.Empty;
    }

    public class EmployeeFids
    {
        public string EMPLOYEE_ID { get; set; } = string.Empty;
        public string FID { get; set; } = string.Empty;
    }
}
