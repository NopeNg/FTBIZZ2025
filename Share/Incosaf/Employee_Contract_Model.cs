using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Incosaf
{
    public class Employee_Contract_Model
    {
        [JsonPropertyName("PR_KEY")]
        public Guid PR_KEY { get; set; }

        [JsonPropertyName("EMPLOYEE_ID")]
        public string? EMPLOYEE_ID { get; set; }

        [JsonPropertyName("CONTRACT_TYPE_ID")]
        public string? CONTRACT_TYPE_ID { get; set; }

        [JsonPropertyName("START_DATE")]
        public DateTime? START_DATE { get; set; }

        [JsonPropertyName("END_DATE")]
        public DateTime? END_DATE { get; set; }

        [JsonPropertyName("COMMENTS")]
        public string? COMMENTS { get; set; }

        [JsonPropertyName("CONTRACT_NO")]
        public string? CONTRACT_NO { get; set; }

        [JsonPropertyName("CONTRACT_DATE")]
        public DateTime? CONTRACT_DATE { get; set; }

        [JsonPropertyName("CONTRACT_PERIOD")]
        public short? CONTRACT_PERIOD { get; set; }

        [JsonPropertyName("DUTY_RATE")]
        public decimal? DUTY_RATE { get; set; }

        [JsonPropertyName("ORGANIZATION_ID")]
        public string? ORGANIZATION_ID { get; set; }

        [JsonPropertyName("EXTRA_STRING_1")]
        public string? EXTRA_STRING_1 { get; set; }

        [JsonPropertyName("EXTRA_STRING_2")]
        public string? EXTRA_STRING_2 { get; set; }

        [JsonPropertyName("EXTRA_STRING_3")]
        public string? EXTRA_STRING_3 { get; set; }

        [JsonPropertyName("REVIEW_RESULT")]
        public string? REVIEW_RESULT { get; set; }

        [JsonPropertyName("IS_SALARY_NET")]
        public short IS_SALARY_NET { get; set; }

        [JsonPropertyName("STATUS_APPROVE")]
        public string? STATUS_APPROVE { get; set; }

        [JsonPropertyName("POINT_EVALUATION")]
        public decimal? POINT_EVALUATION { get; set; }

        [JsonPropertyName("MODIFIED_DATE")]
        public DateTime? MODIFIED_DATE { get; set; }

        [JsonPropertyName("LOCAL_NETWORK")]
        public string? LOCAL_NETWORK { get; set; }

        [JsonPropertyName("CONTRACT_PROGRESS_ID")]
        public string? CONTRACT_PROGRESS_ID { get; set; }

        [JsonPropertyName("EMPLOYEE_NAME")]
        public string? EMPLOYEE_NAME { get; set; }

        [JsonPropertyName("CONTRACT_TYPE_NAME")]
        public string? CONTRACT_TYPE_NAME { get; set; }

        [JsonPropertyName("ORGANIZATION_NAME")]
        public string? ORGANIZATION_NAME { get; set; }

        [JsonPropertyName("CONTRACT_PROGRESS_NAME")]
        public string? CONTRACT_PROGRESS_NAME { get; set; }
    }
}
