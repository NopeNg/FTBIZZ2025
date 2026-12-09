using System;
using System.Text.Json.Serialization;

namespace Share.Incosaf
{
    public class Get_Project_Info_Mobile
    {
        [JsonPropertyName("JOB_ID")]
        public string? JOB_ID { get; set; } = string.Empty;

        [JsonPropertyName("EMPLOYEE_NAME")]
        public string? EMPLOYEE_NAME { get; set; } = string.Empty;

        [JsonPropertyName("JOB_NAME")]
        public string? JOB_NAME { get; set; } = string.Empty;

        [JsonPropertyName("JOB_ADDRESS")]
        public string? JOB_ADDRESS { get; set; } = string.Empty;

        [JsonPropertyName("COMMUNES_NAME")]
        public string? COMMUNES_NAME { get; set; } = string.Empty;

        [JsonPropertyName("DISTRICT_NAME")]
        public string? DISTRICT_NAME { get; set; } = string.Empty;

        [JsonPropertyName("PROVINCE_NAME")]
        public string? PROVINCE_NAME { get; set; } = string.Empty;

        [JsonPropertyName("JOB_DAY_START_PLAN")]
        public DateTime? JOB_DAY_START_PLAN { get; set; }

        [JsonPropertyName("FILE_COUNT")]
        public int FILE_COUNT { get; set; }
    }
}
