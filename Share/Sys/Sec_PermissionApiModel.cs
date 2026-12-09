using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Sys
{
    public class Sec_PermissionApiModel
    {
        [JsonPropertyName("PR_KEY")] 
        public Guid PR_KEY { get; set; }
        [JsonPropertyName("USER_GROUP_ID")] 
        public string? USER_GROUP_ID { get; set; }
        [JsonPropertyName("FUNCTION_ID")] 
        public string? FUNCTION_ID { get; set; }
        [JsonPropertyName("PERMISSION_TYPE")] 
        public string? PERMISSION_TYPE { get; set; }
        [JsonPropertyName("DESCRIPTION")] 
        public string? DESCRIPTION { get; set; }
        [JsonPropertyName("ACTIVE")] 
        public bool ACTIVE { get; set; }
    }
    public class GroupPermMapping
    {
        [JsonPropertyName("USER_GROUP_ID")]
        public string USER_GROUP_ID { get; set; } = string.Empty;
        [JsonPropertyName("FUNCTION_ID")]
        public string FUNCTION_ID { get; set; } = string.Empty;
    }
}
