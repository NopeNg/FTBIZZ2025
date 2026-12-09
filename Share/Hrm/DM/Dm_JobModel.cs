using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Share.Hrm.DM
{
    public class Dm_JobModel
    {
        [JsonPropertyName("JOB_ID")]
        public string JOB_ID { get; set; } = string.Empty;
        [JsonPropertyName("JOB_NAME")]
        public string JOB_NAME { get; set; } = string.Empty;

    }
}
