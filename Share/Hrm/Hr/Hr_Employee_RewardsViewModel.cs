using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Share.Hrm.Hr
{
    [Table("HR_EMPLOYEE_REWARDS_FAULTS")]
    public class Hr_Employee_RewardsViewModel
    {
        [Key]
        [JsonPropertyName("PR_KEY")]
        public Guid? PR_KEY { get; set; }

        [JsonPropertyName("EMPLOYEE_ID")]
        public string EMPLOYEE_ID { get; set; } = string.Empty;

        [JsonPropertyName("TYPE_RF")]
        public string TYPE_RF { get; set; } = string.Empty;

        [JsonPropertyName("DATE_CREATE")]
        public DateTime? DATE_CREATE { get; set; }

        [JsonPropertyName("NUM_DEC")]
        public string NUM_DEC { get; set; } = string.Empty;

        [JsonPropertyName("DATE_DEC")]
        public DateTime? DATE_DEC { get; set; }

        [JsonPropertyName("COMMENT")]
        public string COMMENT { get; set; } = string.Empty;

        [JsonPropertyName("REASON_PRAISE")]
        public string REASON_PRAISE { get; set; } = string.Empty;

        [JsonPropertyName("FORM_OF_PRAISE")]
        public string FORM_OF_PRAISE { get; set; } = string.Empty;

        [JsonPropertyName("PRAISE_VALUE")]
        public decimal? PRAISE_VALUE { get; set; }

        [JsonPropertyName("PRAISE_STATUS")]
        public string PRAISE_STATUS { get; set; } = string.Empty;

        [JsonPropertyName("RANK")]
        public int RANK { get; set; }

        [JsonPropertyName("GROUP_REWARDS_FAULTS_ID")]
        public string GROUP_REWARDS_FAULTS_ID { get; set; } = string.Empty;

        [JsonPropertyName("EMPLOYEE_ID_MAKE_RECORD")]
        public string EMPLOYEE_ID_MAKE_RECORD { get; set; } = string.Empty;

        [JsonPropertyName("FORM_REWARDS_FAULTS_ID")]
        public string FORM_REWARDS_FAULTS_ID { get; set; } = string.Empty;

        [JsonPropertyName("COMMENT1")]
        public string COMMENT1 { get; set; } = string.Empty;

        [JsonPropertyName("COMMENT2")]
        public string COMMENT2 { get; set; } = string.Empty;

        [JsonPropertyName("COMMENT3")]
        public string COMMENT3 { get; set; } = string.Empty;

        [JsonPropertyName("COMMENT4")]
        public string COMMENT4 { get; set; } = string.Empty;

        [JsonPropertyName("COMMENT5")]
        public string COMMENT5 { get; set; } = string.Empty;

        [JsonPropertyName("NUM_MONTH")]
        public int NUM_MONTH { get; set; }
    }
}