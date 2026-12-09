using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Incosaf
{
    public class SendReportDto
    {
        [JsonPropertyName("JOB_ID")]
        public string? JOB_ID { get; set; } = string.Empty;
        [JsonPropertyName("NOTE")]
        public string? NOTE { get; set; } = string.Empty;
    }

    public class SendContractDto
    {
        [JsonPropertyName("JOB_ID")]
        public string? JOB_ID { get; set; } = string.Empty;
    }

    public class CheckInOutDto
    {
        [JsonPropertyName("JOB_ID")]
        public string JOB_ID { get; set; } = string.Empty;
        [JsonPropertyName("TYPE")]
        public string TYPE { get; set; } = string.Empty;
        [JsonPropertyName("IMG_CHECK")]
        public string IMG_CHECK { get; set; } = string.Empty;
        [JsonPropertyName("ADRRESS_MAP")]
        public string ADRRESS_MAP { get; set; } = string.Empty;
    }
    public class ApprovalDto
    {
        public string[]? ids { get; set; }
        public string? note { get; set; }
    }
    public class CancelDto
    {
        public string[]? ids { get; set; }
        public string? note { get; set; }
    }

}


