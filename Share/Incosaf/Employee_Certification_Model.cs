using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Incosaf
{
    public class Employee_Certification_Model
    {
        [JsonPropertyName("PR_KEY")]
        public Guid PR_KEY { get; set; }

        [JsonPropertyName("FR_KEY")]
        public Guid FR_KEY { get; set; }

        [JsonPropertyName("EMPLOYEE_ID")]
        public string? EMPLOYEE_ID { get; set; }

        [JsonPropertyName("EMPLOYEE_NAME")]
        public string? EMPLOYEE_NAME { get; set; }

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

        [JsonPropertyName("CERTIFICATION_NAME")]
        public string? CERTIFICATION_NAME { get; set; }

        [JsonPropertyName("SPECIALIZED_NAME")]
        public string? SPECIALIZED_NAME { get; set; }

        [JsonPropertyName("HR_CENTER_NAME")]
        public string? HR_CENTER_NAME { get; set; }

        [JsonPropertyName("NATIONALITY_NAME")]
        public string? NATIONALITY_NAME { get; set; }
    }
}
