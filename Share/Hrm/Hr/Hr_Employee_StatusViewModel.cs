using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Share.Hrm.Hr
{

    public class Hr_Employee_StatusViewModel
    {
        public string? EMPLOYEE_ID { get; set; }
        public string? EMPLOYEE_STATUS_ID { get; set; }
        public DateTime? EMPLOYEE_STATUS_DATE { get; set; }
        public string? COMMENTS { get; set; }
        public string? STATUS_DECISION_NO { get; set; }
        public DateTime? FILING_DATE { get; set; }
        public string? STATUS_EXTRA_STRING_1 { get; set; }
        public string? STATUS_EXTRA_STRING_2 { get; set; }
    }

    [Table("HR_EMPLOYEE_STATUS")]
    public class Hr_Employee_StatusView
    {
        // Các cột từ HR_EMPLOYEE_STATUS (entity)
        [Key]
        [JsonPropertyName("PR_KEY")]
        public Guid PR_KEY { get; set; }

        [JsonPropertyName("EMPLOYEE_ID")]
        public string? EMPLOYEE_ID { get; set; }

        [JsonPropertyName("EMPLOYEE_STATUS_ID")]
        public string? EMPLOYEE_STATUS_ID { get; set; }

        [JsonPropertyName("EMPLOYEE_STATUS_DATE")]
        public DateTime? EMPLOYEE_STATUS_DATE { get; set; }

        [JsonPropertyName("COMMENTS")]
        public string? COMMENTS { get; set; }

        [JsonPropertyName("IS_CURRENT")]
        public short? IS_CURRENT { get; set; }

        [JsonPropertyName("STATUS_DECISION_NO")]
        public string? STATUS_DECISION_NO { get; set; }

        [JsonPropertyName("STATUS_DECISION_DATE")]
        public DateTime? STATUS_DECISION_DATE { get; set; }

        [JsonPropertyName("ORGANIZATION_ID")]
        public string? ORGANIZATION_ID { get; set; }

        [JsonPropertyName("FILING_DATE")]
        public DateTime? FILING_DATE { get; set; }

        [JsonPropertyName("STATUS_EXTRA_STRING_1")]
        public string? STATUS_EXTRA_STRING_1 { get; set; }

        [JsonPropertyName("STATUS_EXTRA_STRING_2")]
        public string? STATUS_EXTRA_STRING_2 { get; set; }

        [JsonPropertyName("MODIFIED_DATE")]
        public DateTime? MODIFIED_DATE { get; set; }

        [JsonPropertyName("LOCAL_NETWORK")]
        public string? LOCAL_NETWORK { get; set; }

        [JsonPropertyName("REASON_OFF_ID")]
        public string? REASON_OFF_ID { get; set; }

        [JsonPropertyName("STA_TXT_A1")]
        public string? STA_TXT_A1 { get; set; }

        [JsonPropertyName("STA_TXT_A2")]
        public string? STA_TXT_A2 { get; set; }

        [JsonPropertyName("STA_TXT_A3")]
        public string? STA_TXT_A3 { get; set; }

        [JsonPropertyName("STA_TXT_A4")]
        public string? STA_TXT_A4 { get; set; }

        [JsonPropertyName("STA_TXT_A5")]
        public string? STA_TXT_A5 { get; set; }

        [JsonPropertyName("STA_NUM_A1")]
        public decimal? STA_NUM_A1 { get; set; }

        [JsonPropertyName("STA_NUM_A2")]
        public decimal? STA_NUM_A2 { get; set; }

        [JsonPropertyName("STA_NUM_A3")]
        public decimal? STA_NUM_A3 { get; set; }

        [JsonPropertyName("STA_NUM_A4")]
        public decimal? STA_NUM_A4 { get; set; }

        [JsonPropertyName("STA_NUM_A5")]
        public decimal? STA_NUM_A5 { get; set; }

        [JsonPropertyName("STA_DT_A1")]
        public DateTime? STA_DT_A1 { get; set; }

        [JsonPropertyName("STA_DT_A2")]
        public DateTime? STA_DT_A2 { get; set; }

        [JsonPropertyName("STA_DT_A3")]
        public DateTime? STA_DT_A3 { get; set; }

        [JsonPropertyName("STA_DT_A4")]
        public DateTime? STA_DT_A4 { get; set; }

        [JsonPropertyName("STA_DT_A5")]
        public DateTime? STA_DT_A5 { get; set; }
    }
}
