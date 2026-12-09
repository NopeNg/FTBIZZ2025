using System;
using System.Text.Json.Serialization;

namespace Share.Auth
{
    public class PasswordPolicyModel
    {
        [JsonPropertyName("MIN_LENGTH")]
        public int MIN_LENGTH { get; set; }

        [JsonPropertyName("MAX_LENGTH")]
        public int MAX_LENGTH { get; set; }

        [JsonPropertyName("REQUIRE_UPPERCASE")]
        public bool REQUIRE_UPPERCASE { get; set; }

        [JsonPropertyName("REQUIRE_LOWERCASE")]
        public bool REQUIRE_LOWERCASE { get; set; }

        [JsonPropertyName("REQUIRE_NUMBER")]
        public bool REQUIRE_NUMBER { get; set; }

        [JsonPropertyName("REQUIRE_SPECIAL_CHAR")]
        public bool REQUIRE_SPECIAL_CHAR { get; set; }

        [JsonPropertyName("ALLOWED_SPECIAL_CHARS")]
        public string? ALLOWED_SPECIAL_CHARS { get; set; }

        [JsonPropertyName("MAX_REPEATED_CHARS")]
        public int MAX_REPEATED_CHARS { get; set; }

        [JsonPropertyName("DISALLOW_USERNAME")]
        public bool DISALLOW_USERNAME { get; set; }
    }
}

