using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Share.Hrm.Leave
{
    public class Dm_Hr_Leave_ReasonModel
    {
        [JsonPropertyName("LEAVE_REASON_ID")] public string LEAVE_REASON_ID { get; set; } = string.Empty;
        [JsonPropertyName("LEAVE_REASON_NAME")] public string LEAVE_REASON_NAME { get; set; } = string.Empty;
        [JsonPropertyName("SHORT_NAME")] public string SHORT_NAME { get; set; } = string.Empty;
        [JsonPropertyName("HR_REASON_TYPE")] public string HR_REASON_TYPE { get; set; } = string.Empty;
        [JsonPropertyName("HR_UNIT_REASON_TYPE")] public string HR_UNIT_REASON_TYPE { get; set; } = string.Empty;
        [JsonPropertyName("LEAVE_REASON_COLOR")] public string LEAVE_REASON_COLOR { get; set; } = string.Empty;
        [JsonPropertyName("IS_LEAVE")] public short IS_LEAVE { get; set; }
        [JsonPropertyName("IS_PRIORITY")] public short IS_PRIORITY { get; set; }
        [JsonPropertyName("IS_NOT_OVERTIME")] public short IS_NOT_OVERTIME { get; set; }
        [JsonPropertyName("IS_OVERRIDE_SHIFT")] public short IS_OVERRIDE_SHIFT { get; set; }
        [JsonPropertyName("BREAK_TIME")] public decimal BREAK_TIME { get; set; }
        [JsonPropertyName("BREAK_TIME_TMP")] public decimal BREAK_TIME_TMP { get; set; }
        [JsonPropertyName("LIST_WORK_DAY_TMP")] public string LIST_WORK_DAY_TMP { get; set; } = string.Empty;
        [JsonPropertyName("LIST_WORKING_DAY")] public string LIST_WORKING_DAY { get; set; } = string.Empty;
        [JsonPropertyName("LEAVE_REASON_NAME_EN")] public string LEAVE_REASON_NAME_EN { get; set; } = string.Empty;
        [JsonPropertyName("LEAVE_REASON_NAME_OTHER")] public string LEAVE_REASON_NAME_OTHER { get; set; } = string.Empty;
        [JsonPropertyName("QUANTITY_DAY_MONTH")] public decimal QUANTITY_DAY_MONTH { get; set; }
        [JsonPropertyName("QUANTITY_DAY_YEAR")] public decimal QUANTITY_DAY_YEAR { get; set; }
        [JsonPropertyName("QUANTITY_YEAR_INCREASE")] public int QUANTITY_YEAR_INCREASE { get; set; }
        [JsonPropertyName("HOUR_BEFORE")] public decimal HOUR_BEFORE { get; set; }
        [JsonPropertyName("ADVENCE")] public decimal ADVENCE { get; set; }
        [JsonPropertyName("ACTIVE")] public short ACTIVE { get; set; }
        [JsonPropertyName("ACTIVE_WEB")] public short ACTIVE_WEB { get; set; }
        [JsonPropertyName("USER_ID")] public string USER_ID { get; set; } = string.Empty;
        [JsonPropertyName("STT_WEB")] public int STT_WEB { get; set; }
        [JsonPropertyName("UNIT_MEASUREMENT")] public string UNIT_MEASUREMENT { get; set; } = string.Empty;
    }
}
