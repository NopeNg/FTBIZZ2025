using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Auth
{
    public class UserInfo
    {
        [JsonPropertyName("USER_ID")] public string? USER_ID { get; set; }
        [JsonPropertyName("USER_GROUP_ID")] public string? USER_GROUP_ID { get; set; }
        [JsonPropertyName("USER_NAME")] public string? USER_NAME { get; set; }
        [JsonPropertyName("EMPLOYEE_ID")] public string? EMPLOYEE_ID { get; set; }
        [JsonPropertyName("ACTIVE")] public int? ACTIVE { get; set; }
        [JsonPropertyName("ORGANIZATION_ID")] public string? ORGANIZATION_ID { get; set; }
        //[JsonPropertyName("USER_KEY")] public string? USER_KEY { get; set; }
        [JsonPropertyName("USER_TYPE")] public string? USER_TYPE { get; set; }
        [JsonPropertyName("FIRST_LOGIN")] public bool FIRST_LOGIN { get; set; }
        [JsonPropertyName("MODULE_LIST")] public string? MODULE_LIST { get; set; }
        [JsonPropertyName("ADDRESS")] public string? ADDRESS { get; set; }
        [JsonPropertyName("ORGANIZATION_NAME_DISPLAY")] public string? ORGANIZATION_NAME_DISPLAY { get; set; }
        [JsonPropertyName("ORGANIZATION_NAME_SHORT")] public string? ORGANIZATION_NAME_SHORT { get; set; }
        [JsonPropertyName("PARENT_ORGANIZATION_ID")] public string? PARENT_ORGANIZATION_ID { get; set; }
        [JsonPropertyName("IS_PORTAL")] public bool IS_PORTAL { get; set; } = true;
        [JsonPropertyName("LIST_USER_GROUP")] public string? LIST_USER_GROUP { get; set; }
        [JsonPropertyName("PR_ORGANIZATION_LIST")] public string? PR_ORGANIZATION_LIST { get; set; }
        [JsonPropertyName("EMPLOYEE_NAME")] public string? EMPLOYEE_NAME { get; set; }
        [JsonPropertyName("POSITION_ID")] public string? POSITION_ID { get; set; }
        [JsonPropertyName("POSITION_NAME")] public string? POSITION_NAME { get; set; }
        [JsonPropertyName("SERVICE_LINE_ID")] public string? SERVICE_LINE_ID { get; set; }
        [JsonPropertyName("PR_ORGANIZATION_ID")] public string? PR_ORGANIZATION_ID { get; set; }
        [JsonPropertyName("PR_ORGANIZATION_NAME")] public string? PR_ORGANIZATION_NAME { get; set; }
        [JsonPropertyName("EMPLOYEE_STATUS_ID")] public string? EMPLOYEE_STATUS_ID { get; set; }
        [JsonPropertyName("DATE_COMPANY")] public DateTime? DATE_COMPANY { get; set; }
        [JsonPropertyName("WORK_EMAIL")] public string? WORK_EMAIL { get; set; }
        [JsonPropertyName("MOBILE_PHONE")] public string? MOBILE_PHONE { get; set; }
        
    }
}
