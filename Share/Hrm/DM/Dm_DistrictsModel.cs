using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Share.Hrm.DM
{
    public class Dm_DistrictsModel
    {
        [Key][JsonPropertyName("DISTRICT_ID")]
        public string? DISTRICT_ID { get; set; }

        [JsonPropertyName("DISTRICT_NAME")]
        public string? DISTRICT_NAME { get; set; }

        [JsonPropertyName("PROVINCE_ID")]
        public string? PROVINCE_ID { get; set; }
    }
}
