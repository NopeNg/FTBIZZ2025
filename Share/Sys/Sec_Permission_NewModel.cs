using System.Text.Json.Serialization;

namespace Share.Sys
{
    public class Sec_Permission_NewModel
    {
        [JsonPropertyName("PR_KEY")] public Guid PR_KEY { get; set; }
        [JsonPropertyName("FUNCTION_ID")] public string? FUNCTION_ID { get; set; }
        [JsonPropertyName("USER_GROUP_ID")] public string? USER_GROUP_ID { get; set; }
        [JsonPropertyName("MODULE_ID")] public string? MODULE_ID { get; set; }
        [JsonPropertyName("PER_DESCRIPTION")] public string? PER_DESCRIPTION { get; set; }
        [JsonPropertyName("COMMENTS")] public string? COMMENTS { get; set; }
        [JsonPropertyName("ACTIVE")] public Int16 ACTIVE { get; set; }
        [JsonPropertyName("IS_VIEW")] public Int16 IS_VIEW { get; set; }
        [JsonPropertyName("IS_ADDNEW")] public Int16 IS_ADDNEW { get; set; }
        [JsonPropertyName("IS_EDIT")] public Int16 IS_EDIT { get; set; }
        [JsonPropertyName("IS_DELETE")] public Int16 IS_DELETE { get; set; }
        [JsonPropertyName("IS_EXECUTE")] public Int16 IS_EXECUTE { get; set; }
        [JsonPropertyName("PERMISSION_TYPE")] public string? PERMISSION_TYPE { get; set; }
    }
}