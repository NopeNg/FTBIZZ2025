using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Share.Hrm.Hr
{
    public class Hr_Employee_HistoryViewModel
    {
        public string? EMPLOYEE_ID { get; set; }
        public DateTime? START_DATE { get; set; }
        public DateTime? END_DATE { get; set; }
        public string? POSITION { get; set; }
        public string? WORK_HISTORY { get; set; }
        public string? DESC_OF_WORK { get; set; }
        public decimal? SALARY_POINT1 { get; set; }
        public string? REASON_OFF { get; set; }
    }

    // View model hiển lý lịch sử công nhân theo entity HR_EMPLOYEE_HISTORY
    [Table("HR_EMPLOYEE_HISTORY")]
    public class Hr_Employee_HistoryView
    {
        [Key]
        // Các cột từ HR_EMPLOYEE_HISTORY (entity)
        [JsonPropertyName("PR_KEY")]
        public Guid PR_KEY { get; set; }

        [JsonPropertyName("EMPLOYEE_ID")]
        public string? EMPLOYEE_ID { get; set; }

        [JsonPropertyName("START_DATE")]
        public DateTime? START_DATE { get; set; }

        [JsonPropertyName("END_DATE")]
        public DateTime? END_DATE { get; set; }

        [JsonPropertyName("WORK_HISTORY")]
        public string? WORK_HISTORY { get; set; }

        [JsonPropertyName("HISTORY_NO")]
        public string? HISTORY_NO { get; set; }

        [JsonPropertyName("POSITION")]
        public string? POSITION { get; set; }

        [JsonPropertyName("SALARY_POINT1")]
        public decimal? SALARY_POINT1 { get; set; }

        [JsonPropertyName("SALARY_POINT2")]
        public decimal? SALARY_POINT2 { get; set; }

        [JsonPropertyName("SALARY_POINT3")]
        public decimal? SALARY_POINT3 { get; set; }

        [JsonPropertyName("COMMENT")]
        public string? COMMENT { get; set; }

        [JsonPropertyName("SALARY_AMOUNT1")]
        public decimal? SALARY_AMOUNT1 { get; set; }

        [JsonPropertyName("SALARY_AMOUNT2")]
        public decimal? SALARY_AMOUNT2 { get; set; }

        [JsonPropertyName("ORGANIZATION_ID")]
        public string? ORGANIZATION_ID { get; set; }

        [JsonPropertyName("DEPARTMENTS")]
        public string? DEPARTMENTS { get; set; }

        [JsonPropertyName("DESC_OF_WORK")]
        public string? DESC_OF_WORK { get; set; }

        [JsonPropertyName("REASON_OFF")]
        public string? REASON_OFF { get; set; }

        [JsonPropertyName("STRING_HISTORY_1")]
        public string? STRING_HISTORY_1 { get; set; }

        [JsonPropertyName("STRING_HISTORY_2")]
        public string? STRING_HISTORY_2 { get; set; }

        [JsonPropertyName("WORK_HISTORY_OTHER")]
        public string? WORK_HISTORY_OTHER { get; set; }

        [JsonPropertyName("POSITION_OTHER")]
        public string? POSITION_OTHER { get; set; }
    }
}
