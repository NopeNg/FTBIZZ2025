using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Share.Hrm.Hr
{
    public class Hr_Employee_HealthViewModel
    {
        public string? EMPLOYEE_ID { get; set; }
        public DateTime? DATE_END { get; set; }
        public string? HEALTH_LEVEL { get; set; }
        public string? BLOOD_TYPE { get; set; }
        public string? HEIGHT { get; set; }
        public string? WEIGHT { get; set; }
        public string? HEALTH_STATUS { get; set; }
        public DateTime? EVALUATION_DATE { get; set; }
        public string? COMMENTS { get; set; }
        public string? CERTIFICATE_LINK { get; set; }
    }

    [Table("HR_EMPLOYEE_HEALTH")]
    public class Hr_Employee_Health_View
    {
        [Key]
        [JsonPropertyName("PR_KEY")]
        public Guid PR_KEY { get; set; }

        [JsonPropertyName("EMPLOYEE_ID")]
        public string EMPLOYEE_ID { get; set; } = string.Empty;

        [JsonPropertyName("HEALTH_LEVEL")]
        public string? HEALTH_LEVEL { get; set; }

        [JsonPropertyName("BLOOD_TYPE")]
        public string? BLOOD_TYPE { get; set; }

        [JsonPropertyName("HEIGHT")]
        public string? HEIGHT { get; set; }

        [JsonPropertyName("WEIGHT")]
        public string? WEIGHT { get; set; }

        [JsonPropertyName("HEALTH_STATUS")]
        public string? HEALTH_STATUS { get; set; }

        [JsonPropertyName("COMMENTS")]
        public string? COMMENTS { get; set; }

        [JsonPropertyName("DISEASES")]
        public string? DISEASES { get; set; }

        [JsonPropertyName("EVALUATION_DATE")]
        public DateTime? EVALUATION_DATE { get; set; }

        [JsonPropertyName("DATE_END")]
        public DateTime? DATE_END { get; set; }

        [JsonPropertyName("EXAMINATION_NO")]
        public string? EXAMINATION_NO { get; set; }

        [JsonPropertyName("EXAMINATION_PLACE")]
        public string? EXAMINATION_PLACE { get; set; }

        [JsonPropertyName("CERTIFICATE_LINK")]
        public string? CERTIFICATE_LINK { get; set; }

        // Employee information
        [JsonPropertyName("DOB")]
        public DateTime? DOB { get; set; }

        [JsonPropertyName("EMPLOYEE_NAME")]
        public string? EMPLOYEE_NAME { get; set; }

        [JsonPropertyName("POSITION_ID")]
        public string? POSITION_ID { get; set; }

        [JsonPropertyName("POSITION_NAME")]
        public string? POSITION_NAME { get; set; }

        [JsonPropertyName("ORGANIZATION_ID")]
        public string? ORGANIZATION_ID { get; set; }

        [JsonPropertyName("ORGANIZATION_NAME")]
        public string? ORGANIZATION_NAME { get; set; }

        [JsonPropertyName("PR_ORGANIZATION_ID")]
        public string? PR_ORGANIZATION_ID { get; set; }

        [JsonPropertyName("HR_PARENT_ORGANIZATION_ID")]
        public string? HR_PARENT_ORGANIZATION_ID { get; set; }

        [JsonPropertyName("EMPLOYEE_STATUS_ID")]
        public string? EMPLOYEE_STATUS_ID { get; set; }
    }
}
