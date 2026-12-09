using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Hrm.DM
{
    public class Dm_CommunesModel
    {
        [Key][JsonPropertyName("COMMUNES_ID")]
        public string? COMMUNES_ID { get; set; }

        [JsonPropertyName("COMMUNES_NAME")]
        public string? COMMUNES_NAME { get; set; }

        [JsonPropertyName("DISTRICT_ID")]
        public string? DISTRICT_ID { get; set; }
    }
}
