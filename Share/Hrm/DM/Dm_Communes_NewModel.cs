using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Share.Hrm.DM
{
    public class Dm_Communes_NewModel
    {
        [Key][JsonPropertyName("COMMUNES_ID")]
        public string? COMMUNES_ID { get; set; }

        [JsonPropertyName("COMMUNES_NAME")]
        public string? COMMUNES_NAME { get; set; }

        [JsonPropertyName("PROVINCE_ID")]
        public string? PROVINCE_ID { get; set; }
    }
}
