using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Share.Hrm.DM
{
    [Table("DM_PR_REASON")]
    public class Dm_Pr_ReasonModel
    {
        [Key]
        [JsonPropertyName("REASON_ID")] public string REASON_ID { get; set; } = string.Empty;
        [JsonPropertyName("REASON_NAME")] public string REASON_NAME { get; set; } = string.Empty;
    }

    public class Dm_Pr_ReasonViewModel : Dm_Pr_ReasonModel
    {
    }
}