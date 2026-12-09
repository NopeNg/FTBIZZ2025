using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Auth
{
    public class Sec_App_DeviceViewModel
    {
        [Key][JsonPropertyName("DEVICE_ID")]
        public string? DEVICE_ID { get; set; }
        [JsonPropertyName("DEVICE_NAME")]
        public string? DEVICE_NAME { get; set; }
        [JsonPropertyName("PLATFORM")]
        public string? PLATFORM { get; set; }
        [JsonPropertyName("OS_VERSION")]
        public string? OS_VERSION { get; set; }
        [JsonPropertyName("APP_VERSION")]
        public string? APP_VERSION { get; set; }
        [JsonPropertyName("CREATED_DATE")]
        public DateTime? CREATED_DATE { get; set; }
    }
}
