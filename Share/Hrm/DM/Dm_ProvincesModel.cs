using System.Text.Json.Serialization;

namespace Share.Hrm.DM
{
    public class Dm_ProvincesModel
    {
        [JsonPropertyName("PROVINCE_ID")]
        public string? PROVINCE_ID { get; set; }

        [JsonPropertyName("PROVINCE_NAME")]
        public string? PROVINCE_NAME { get; set; }
    }
}

