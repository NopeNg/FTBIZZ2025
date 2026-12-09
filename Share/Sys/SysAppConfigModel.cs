using Main.Utilities;
using Share.Constants;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Share.Sys
{
    public class SysAppConfigModel
    {
        [Key]
        [Alias(nameof(Aliases.SAC))]
        [JsonPropertyName("APP_ID")]
        public string APP_ID { get; set; } = string.Empty;

        [Alias(nameof(Aliases.SAC))]
        [JsonPropertyName("APP_NAME")]
        public string? APP_NAME { get; set; }

        [Alias(nameof(Aliases.SAC))]
        [JsonPropertyName("CONFIG")]
        public string? CONFIG { get; set; }

        [Alias(nameof(Aliases.SAC))]
        [JsonPropertyName("CONFIG_COLUMN")]
        public string? CONFIG_COLUMN { get; set; }

        [Alias(nameof(Aliases.SAC))]
        [JsonPropertyName("USER_ID")]
        public string? USER_ID { get; set; }
    }
}
