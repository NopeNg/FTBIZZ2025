using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Share.Hrm.Hr
{
    [Table("HR_CANDIDATES_DOCUMENT_DETAIL")]  
    public class Hr_Cd_DocDetailViewModel
    {
        [Key]
        [JsonPropertyName("PR_KEY")]
        public Guid? PR_KEY { get; set; }

        [JsonPropertyName("CANDIDATES_ID")]
        public string CANDIDATES_ID { get; set; } = string.Empty;

        [JsonPropertyName("EMPLOYEE_ID")]
        public string EMPLOYEE_ID { get; set; } = string.Empty;

        [JsonPropertyName("DOCUMENT_ID")]
        public string DOCUMENT_ID { get; set; } = string.Empty;

        [JsonPropertyName("PROFILE")]
        public string PROFILE { get; set; } = string.Empty;

        [JsonPropertyName("PROFILE_REQUIRE")]
        public int PROFILE_REQUIRE { get; set; }

        [JsonPropertyName("PROFILE_HAND_IN")]
        public int PROFILE_HAND_IN { get; set; }

        [JsonPropertyName("IS_COMPLETE")]
        public short IS_COMPLETE { get; set; }

        [JsonPropertyName("COMMENTS")]
        public string COMMENTS { get; set; } = string.Empty;

        [JsonPropertyName("STT")]
        public int STT { get; set; }

        [JsonPropertyName("ATTACH")]
        public string ATTACH { get; set; } = string.Empty;

        [JsonPropertyName("STATUS_ROWS")]
        public short STATUS_ROWS { get; set; }
    }
}