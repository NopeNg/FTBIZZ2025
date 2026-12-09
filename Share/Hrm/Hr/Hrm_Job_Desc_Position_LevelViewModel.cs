using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Share.Hrm.Hr
{
    [Table("HRM_JOB_DESC_POSITION_LEVEL")]
    public class Hrm_Job_Desc_Position_LevelModel
    {
        // Các trường bảng PR_PIT_REDUCTION
        [Key]
        [JsonPropertyName("PR_KEY")]
        public Guid? PR_KEY { get; set; }

        [JsonPropertyName("POSITION_ID")]
        public string? POSITION_ID { get; set; }

        [JsonPropertyName("EMPLOYEE_LEVEL_ID")]
        public string? EMPLOYEE_LEVEL_ID { get; set; }

        [JsonPropertyName("JOB_DESCRIPTION")]
        public string? JOB_DESCRIPTION { get; set; }

        [JsonPropertyName("JOB_RESPONS")]
        public string? JOB_RESPONS { get; set; }

        [JsonPropertyName("JOB_REQUEST")]
        public string? JOB_REQUEST { get; set; }

        [JsonPropertyName("JOB_BENEFITS")]
        public string? JOB_BENEFITS { get; set; }

        [JsonPropertyName("JOB_PATHFILE")]
        public string? JOB_PATHFILE { get; set; }

        [JsonPropertyName("ACTIVE")]
        public int? ACTIVE { get; set; }

        [JsonPropertyName("DATE_CREATED")]
        public DateTime? DATE_CREATED { get; set; }

        [JsonPropertyName("USER_ID")]
        public string? USER_ID { get; set; }

        [JsonPropertyName("ORGANIZATION_ID")]
        public string? ORGANIZATION_ID { get; set; }

        [JsonPropertyName("POSITION_NAME")]
        public string? POSITION_NAME { get; set; }

        [JsonPropertyName("EMPLOYEE_LEVEL_NAME")]
        public string? EMPLOYEE_LEVEL_NAME { get; set; }
    }
}
