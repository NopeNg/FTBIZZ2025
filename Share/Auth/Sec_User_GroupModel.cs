using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Auth
{
    public class Sec_User_GroupModel
    {
        [Key][JsonPropertyName("USER_GROUP_ID")] public string USER_GROUP_ID { get; set; } = string.Empty;
        [JsonPropertyName("USER_GROUP_NAME")] public string USER_GROUP_NAME { get; set; } = string.Empty;
        [JsonPropertyName("ACTIVE")] public short ACTIVE { get; set; }
        [JsonPropertyName("MODULE_LIST")] public string MODULE_LIST { get; set; } = string.Empty;
        [JsonPropertyName("ORGANIZATION_LIST")] public string ORGANIZATION_LIST { get; set; } = string.Empty;
        [JsonPropertyName("PR_ORGANIZATION_LIST")] public string PR_ORGANIZATION_LIST { get; set; } = string.Empty;
        [JsonPropertyName("IS_PORTAL")] public bool IS_PORTAL { get; set; }
    }
    public class UserGroupReload
    {
        [JsonPropertyName("USER_GROUP_ID")] public string USER_GROUP_ID { get; set; } = string.Empty;
        [JsonPropertyName("USER_GROUP_NAME")] public string USER_GROUP_NAME { get; set; } = string.Empty;
        [JsonPropertyName("MODULE_LIST")] public string MODULE_LIST { get; set; } = string.Empty;
        [JsonPropertyName("ORGANIZATION_LIST")] public string ORGANIZATION_LIST { get; set; } = string.Empty;
        [JsonPropertyName("PR_ORGANIZATION_LIST")] public string PR_ORGANIZATION_LIST { get; set; } = string.Empty;
        [JsonPropertyName("IS_PORTAL")] public bool IS_PORTAL { get; set; }
    }
}
