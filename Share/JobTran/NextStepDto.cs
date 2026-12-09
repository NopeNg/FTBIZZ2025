using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Share.JobTran
{
    public class NextStepDto
    {
        [JsonPropertyName("EMPLOYEE_ID")] public string EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_NAME")] public string EMPLOYEE_NAME { get; set; } = string.Empty;
        [JsonPropertyName("STEP_ID")] public int STEP_ID { get; set; } = 0;
        [JsonPropertyName("JOB_TRAN_STATUS_ID")] public string JOB_TRAN_STATUS_ID { get; set; } = string.Empty;
        [JsonPropertyName("IS_OVER_STEP")] public bool IS_OVER_STEP { get; set; } = default;
        [JsonPropertyName("IS_DEFAUT")] public bool IS_DEFAUT { get; set; } = default;
        [JsonPropertyName("IS_AUTHORIZED")] public bool IS_AUTHORIZED { get; set; } = default;
        [JsonPropertyName("STATUS_AUTHORIZED")] public string STATUS_AUTHORIZED { get; set; } = string.Empty;
        [JsonPropertyName("ACTIVE")] public bool ACTIVE { get; set; } = default;
    }
}
