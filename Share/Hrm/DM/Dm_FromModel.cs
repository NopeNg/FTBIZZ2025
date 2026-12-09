using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Hrm.DM
{
    public class Dm_FromModel
    {
        [JsonPropertyName("ID")] public short? ID { get; set; }
        [JsonPropertyName("NAME")] public string NAME { get; set; } = string.Empty;
    }
}
