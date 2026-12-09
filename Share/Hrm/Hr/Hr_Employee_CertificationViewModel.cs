using System.Text.Json.Serialization;

namespace Share.Hrm.Hr
{
    public class Hr_Employee_CertificationViewModel
    {
        // Các cột từ HR_CERTIFICATION (entity)
        [JsonPropertyName("PR_KEY")]
        public Guid PR_KEY { get; set; }

        [JsonPropertyName("EMPLOYEE_ID")]
        public string? EMPLOYEE_ID { get; set; }

        [JsonPropertyName("CERTIFICATION_ID")]
        public string? CERTIFICATION_ID { get; set; }

        [JsonPropertyName("OBTAIN_DATE")]
        public DateTime? OBTAIN_DATE { get; set; }

        [JsonPropertyName("EXPIRE_DATE")]
        public DateTime? EXPIRE_DATE { get; set; }

        [JsonPropertyName("COMMENTS")]
        public string? COMMENTS { get; set; }

        [JsonPropertyName("SPECIALIZED_ID")]
        public string? SPECIALIZED_ID { get; set; }

        [JsonPropertyName("PLACE_OF_ISSUE")]
        public string? PLACE_OF_ISSUE { get; set; }

        [JsonPropertyName("RESULT_CERTIFICATION")]
        public string? RESULT_CERTIFICATION { get; set; }

        [JsonPropertyName("DATE_TRAINING_START")]
        public DateTime? DATE_TRAINING_START { get; set; }

        [JsonPropertyName("DATE_TRAINING_END")]
        public DateTime? DATE_TRAINING_END { get; set; }

        [JsonPropertyName("RANK")]
        public int RANK { get; set; }

        [JsonPropertyName("HR_CENTER_ID")]
        public string? HR_CENTER_ID { get; set; }

        [JsonPropertyName("FR_KEY")]
        public Guid FR_KEY { get; set; }

        [JsonPropertyName("CERTIFICATION")]
        public string? CERTIFICATION { get; set; }

        [JsonPropertyName("SPECIALIZED")]
        public string? SPECIALIZED { get; set; }

        [JsonPropertyName("NATIONALITY_ID")]
        public string? NATIONALITY_ID { get; set; }

        [JsonPropertyName("COMMENT_EX1")]
        public string? COMMENT_EX1 { get; set; }

        [JsonPropertyName("COMMENT_EX2")]
        public string? COMMENT_EX2 { get; set; }

        [JsonPropertyName("DATE_NOTE")]
        public DateTime? DATE_NOTE { get; set; }

        [JsonPropertyName("EDUCATION_TYPE")]
        public string? EDUCATION_TYPE { get; set; }

        [JsonPropertyName("ACTIVE")]
        public bool ACTIVE { get; set; }

        [JsonPropertyName("CERTIFICATION_NO")]
        public string? CERTIFICATION_NO { get; set; }

        [JsonPropertyName("STATUS")]
        public string? STATUS { get; set; }
        [JsonPropertyName("ATTACH")]
        public string? ATTACH { get; set; }

        [JsonPropertyName("EMPLOYEE_NAME")]
        public string? EMPLOYEE_NAME { get; set; }

        [JsonPropertyName("EMPLOYEE_NAME_OTHER")]
        public string? EMPLOYEE_NAME_OTHER { get; set; }

        [JsonPropertyName("EMPLOYEE_STATUS_ID")]
        public string? EMPLOYEE_STATUS_ID { get; set; }

        [JsonPropertyName("ORGANIZATION_ID")]
        public string? ORGANIZATION_ID { get; set; }

        [JsonPropertyName("PR_ORGANIZATION_ID")]
        public string? PR_ORGANIZATION_ID { get; set; }

        [JsonPropertyName("ATTACH_NAME")]
        public string? ATTACH_NAME { get; set; }

        [JsonPropertyName("PR_ORGANIZATION_NAME")]
        public string? PR_ORGANIZATION_NAME { get; set; }

        [JsonPropertyName("HR_PARENT_ORGANIZATION_ID")]
        public string? HR_PARENT_ORGANIZATION_ID { get; set; }

        [JsonPropertyName("CERTIFICATION_NAME")]
        public string? CERTIFICATION_NAME { get; set; }

        [JsonPropertyName("STATUS_CODE")]
        public string? STATUS_CODE { get; set; }

        [JsonPropertyName("STATUS_NAME")]
        public string? STATUS_NAME { get; set; }

        [JsonPropertyName("REMAINING_TIME")]
        public string? REMAINING_TIME { get; set; }
    }
}