using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Hrm.Leave
{
    public class Hr_Leave_NewModel
    {
        [JsonPropertyName("PR_KEY")] public Guid PR_KEY { get; set; }
        [JsonPropertyName("FR_KEY")] public Guid FR_KEY { get; set; } = Guid.Empty;
        [JsonPropertyName("EFFECTIVE_DATE")] public DateTime EFFECTIVE_DATE { get; set; }
        [JsonPropertyName("LEAVE_REASON_ID")] public string LEAVE_REASON_ID { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_ID")] public string EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("HOUR")] public decimal HOUR { get; set; } = 0m;
        [JsonPropertyName("DESCRIPTION")] public string DESCRIPTION { get; set; } = string.Empty;
        [JsonPropertyName("FROM_HOUR")] public DateTime FROM_HOUR { get; set; }
        [JsonPropertyName("TO_HOUR")] public DateTime TO_HOUR { get; set; }
        [JsonPropertyName("STATUS")] public string STATUS { get; set; } = string.Empty;
        [JsonPropertyName("ACTIVE")] public short ACTIVE { get; set; }
        [JsonPropertyName("USER_ID")] public string USER_ID { get; set; } = string.Empty;
        [JsonPropertyName("USER_ID_MODIFIED")] public string USER_ID_MODIFIED { get; set; } = string.Empty;
        [JsonPropertyName("DATE_CREATE")] public DateTime DATE_CREATE { get; set; }
        [JsonPropertyName("DATE_MODIFIED")] public DateTime DATE_MODIFIED { get; set; }
        [JsonPropertyName("LOCAL_NETWORK")] public string LOCAL_NETWORK { get; set; } = string.Empty;
        [JsonPropertyName("LOCAL_NETWORK_MODIFIED")] public string LOCAL_NETWORK_MODIFIED { get; set; } = string.Empty;
        [JsonPropertyName("EX_NUM_A1")] public decimal EX_NUM_A1 { get; set; } = 0m;
        [JsonPropertyName("EX_NUM_A2")] public decimal EX_NUM_A2 { get; set; } = 0m;
        [JsonPropertyName("EX_NUM_A3")] public decimal EX_NUM_A3 { get; set; } = 0m;
        [JsonPropertyName("EX_TX_A1")] public string EX_TX_A1 { get; set; } = string.Empty;
        [JsonPropertyName("EX_TX_A2")] public string EX_TX_A2 { get; set; } = string.Empty;
        [JsonPropertyName("EX_TX_A3")] public string EX_TX_A3 { get; set; } = string.Empty;
        [JsonPropertyName("EX_CK_A1")] public short EX_CK_A1 { get; set; }
        [JsonPropertyName("EX_CK_A2")] public short EX_CK_A2 { get; set; }
        [JsonPropertyName("EX_CK_A3")] public short EX_CK_A3 { get; set; }
    }
}
