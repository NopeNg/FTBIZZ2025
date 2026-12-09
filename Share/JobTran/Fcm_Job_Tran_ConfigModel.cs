using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.JobTran
{
    public class Fcm_Job_Tran_ConfigModel
    {
        [JsonPropertyName("FCM_TEMPLATE_ID")] public string FCM_TEMPLATE_ID { get; set; } = string.Empty;
        [JsonPropertyName("FCM_TEMPLATE_NAME")] public string FCM_TEMPLATE_NAME { get; set; } = string.Empty;
        [JsonPropertyName("JOB_TRAN_ID")] public string JOB_TRAN_ID { get; set; } = string.Empty;
        [JsonPropertyName("FCM_TITLE")] public string FCM_TITLE { get; set; } = string.Empty;
        [JsonPropertyName("FCM_ICON_URL")] public string FCM_ICON_URL { get; set; } = string.Empty;
        [JsonPropertyName("LIST_COL_USING")] public string LIST_COL_USING { get; set; } = string.Empty;
        [JsonPropertyName("FCM_TEMPLATE_CONTENT")] public string FCM_TEMPLATE_CONTENT { get; set; } = string.Empty;
        [JsonPropertyName("ACTIVE")] public bool ACTIVE { get; set; }
        [JsonPropertyName("CREATED_DATE")] public DateTime CREATED_DATE { get; set; }
        [JsonPropertyName("USER_ID")] public string USER_ID { get; set; } = string.Empty;
        [JsonPropertyName("TYPE_PLAN")] public string TYPE_PLAN { get; set; } = string.Empty;
        [JsonPropertyName("ZBS_TEMPLATE_ID")] public string ZBS_TEMPLATE_ID { get; set; } = string.Empty;
        [JsonPropertyName("ZBS_TEMPLATE_NAME")] public string ZBS_TEMPLATE_NAME { get; set; } = string.Empty;
        [JsonPropertyName("ZBS_ICON_LIGHT_MODE")] public string ZBS_ICON_LIGHT_MODE { get; set; } = string.Empty;
        [JsonPropertyName("ZBS_ICON_DARK_MODE")] public string ZBS_ICON_DARK_MODE { get; set; } = string.Empty;
        [JsonPropertyName("URL_BUTTON")] public string URL_BUTTON { get; set; } = string.Empty;
        [JsonPropertyName("ZBS_BUTTON_TITLE")] public string ZBS_BUTTON_TITLE { get; set; } = string.Empty;
    }
    public class Fcm_Message
    {
        [JsonPropertyName("FCM_TEMPLATE_ID")] public string FCM_TEMPLATE_ID { get; set; } = string.Empty;
        [JsonPropertyName("JOB_TRAN_ID")] public string JOB_TRAN_ID { get; set; } = string.Empty;
        [JsonPropertyName("FCM_TITLE")] public string FCM_TITLE { get; set; } = string.Empty;
        [JsonPropertyName("FCM_ICON_URL")] public string FCM_ICON_URL { get; set; } = string.Empty;
        [JsonPropertyName("JOB_TRAN_URL_APP")] public string JOB_TRAN_URL_APP { get; set; } = string.Empty;
        [JsonPropertyName("JOB_TRAN_URL_REG")] public string JOB_TRAN_URL_REG { get; set; } = string.Empty;
        [JsonPropertyName("JOB_TRAN_URL_COL_REFERENCE")] public string JOB_TRAN_URL_COL_REFERENCE { get; set; } = string.Empty;
        [JsonPropertyName("FCM_TEMPLATE_CONTENT")] public string FCM_TEMPLATE_CONTENT { get; set; } = string.Empty;
        [JsonPropertyName("LIST_COL_USING")] public string LIST_COL_USING { get; set; } = string.Empty;
    }
}
