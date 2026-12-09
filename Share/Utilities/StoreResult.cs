using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Utilities
{
    public class StoreResult
    {
        [JsonPropertyName("PR_KEY")] public Guid PR_KEY { get; set; }
        [JsonPropertyName("ERROR")] public string ERROR { get; set; } = string.Empty;
        [JsonPropertyName("ERROR_MSG")] public string ERROR_MSG { get; set; } = string.Empty;
    }
    public class ErrorInfo
    {
        public string errorId { get; set; } = string.Empty;
        public string errorMsg { get; set; } = string.Empty;
    }


}
