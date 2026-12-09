using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace FTSvn.Data.Entities.Hrm.DM
{
    [Table("DM_PR_REASON")]
    public class Dm_Pr_Reason
    {
        [Key]
        [JsonPropertyName("REASON_ID")]
        public string? REASON_ID { get; set; }

        [JsonPropertyName("REASON_NAME")]
        public string? REASON_NAME { get; set; }
    }
}