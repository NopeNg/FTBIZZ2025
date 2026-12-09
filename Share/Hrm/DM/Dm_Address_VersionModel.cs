using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Share.Hrm.DM
{
    public class Dm_Address_VersionModel
    {
        [Key][JsonPropertyName("VERSION_ID")]
        public string? VERSION_ID { get; set; }

        [JsonPropertyName("VERSION_NAME")]
        public string? VERSION_NAME { get; set; }
    }
}
