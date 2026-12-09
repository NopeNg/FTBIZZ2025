using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Sys
{
    public class Sys_SystemVarModel
    {
        [Key]
        [JsonPropertyName("VAR_NAME")]
        public string VAR_NAME { get; set; } = string.Empty;
        [JsonPropertyName("VAR_VALUE")]
        public string VAR_VALUE { get; set; } = string.Empty;
        [JsonPropertyName("DESCRIPTION")]
        public string DESCRIPTION { get; set; } = string.Empty;
        [JsonPropertyName("VAR_TYPE")]
        public string VAR_TYPE { get; set; } = string.Empty;
        [JsonPropertyName("VAR_GROUP")]
        public string VAR_GROUP { get; set; } = string.Empty;
    }
    public class SystemVarReload
    {
        [JsonPropertyName("VAR_NAME")]
        public string VAR_NAME { get; set; } = string.Empty;
        [JsonPropertyName("VAR_VALUE")]
        public string VAR_VALUE { get; set; } = string.Empty;
    }
}
