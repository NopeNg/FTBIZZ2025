using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Incosaf
{
    public class List_CustommerModel
    {
        [JsonPropertyName("Id")]
        public int Id { get; set; }

        [JsonPropertyName("MaKH")]
        public string? MaKH { get; set; } = string.Empty;

        [JsonPropertyName("Name")]
        public string? Name { get; set; } = string.Empty;

        [JsonPropertyName("Branch")]
        public string? Branch { get; set; } = string.Empty;
    }
}
