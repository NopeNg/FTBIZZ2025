using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Asset
{
    public class Asm_Dm_Assets_GroupModel
    {
        [Key]
        [JsonPropertyName("GROUP_ID")] public string? GROUP_ID { get; set; }
        [JsonPropertyName("GROUP_NAME")] public string? GROUP_NAME { get; set; }
    }
}
