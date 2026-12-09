using System.Text.Json.Serialization;

namespace Share.Hrm.Hr
{
    #nullable enable
    public class Hr_NotificationModel
    {
        [JsonPropertyName("PR_KEY")] public Guid PR_KEY { get; set; }
        [JsonPropertyName("FR_KEY_STEP")] public Guid? FR_KEY_STEP { get; set; }
        [JsonPropertyName("TITLE")] public string? TITLE { get; set; }
        [JsonPropertyName("NOTIFICATION_GROUP_ID")] public string? NOTIFICATION_GROUP_ID { get; set; }
        [JsonPropertyName("NOTIFICATION_TYPE_ID")] public string? NOTIFICATION_TYPE_ID { get; set; }
        [JsonPropertyName("EMPLOYEE_ID")] public string? EMPLOYEE_ID { get; set; }
        [JsonPropertyName("PR_ORGANIZATION_ID")] public string? PR_ORGANIZATION_ID { get; set; }
        [JsonPropertyName("POSITION_ID")] public string? POSITION_ID { get; set; }
        [JsonPropertyName("CONTENTS")] public string? CONTENTS { get; set; }
        [JsonPropertyName("LIST_PR_ORGANIZATION_ID")] public string? LIST_PR_ORGANIZATION_ID { get; set; }
        [JsonPropertyName("LIST_POSITION_ID")] public string? LIST_POSITION_ID { get; set; }
        [JsonPropertyName("LIST_EMPLOYEE_ID")] public string? LIST_EMPLOYEE_ID { get; set; }
        [JsonPropertyName("BRIEFLY")] public string? BRIEFLY { get; set; }
        [JsonPropertyName("IS_NOTICE")] public bool IS_NOTICE { get; set; }
        [JsonPropertyName("IS_NOTICE_ALL")] public bool IS_NOTICE_ALL { get; set; }
        [JsonPropertyName("IMAGE_LINK")] public string? IMAGE_LINK { get; set; }
        [JsonPropertyName("STEP_ID")] public int STEP_ID { get; set; }
        [JsonPropertyName("STEP_EMPLOYEE_ID")] public string? STEP_EMPLOYEE_ID { get; set; }
        [JsonPropertyName("EMPLOYEE_ID_CHECK")] public string? EMPLOYEE_ID_CHECK { get; set; }
        [JsonPropertyName("EMPLOYEE_ID_APPROVED")] public string? EMPLOYEE_ID_APPROVED { get; set; }
        [JsonPropertyName("USER_ID")] public string? USER_ID { get; set; }
        [JsonPropertyName("USER_ID_MODIFIED")] public string? USER_ID_MODIFIED { get; set; }
        [JsonPropertyName("CREATED_DATE")] public DateTime? CREATED_DATE { get; set; }
        [JsonPropertyName("MODIFIED_DATE")] public DateTime? MODIFIED_DATE { get; set; }
        [JsonPropertyName("ACTIVE")] public short ACTIVE { get; set; }
        [JsonPropertyName("IS_SURVEY")] public bool IS_SURVEY { get; set; }
        [JsonPropertyName("IS_COMMENT")] public short IS_COMMENT { get; set; }
        [JsonPropertyName("JOB_TRAN_ID")] public string? JOB_TRAN_ID { get; set; }
        [JsonPropertyName("JOB_TRAN_STATUS_ID")] public string? JOB_TRAN_STATUS_ID { get; set; }

        // Joined fields
        [JsonPropertyName("EMPLOYEE_NAME")] public string? EMPLOYEE_NAME { get; set; }
        [JsonPropertyName("EMPLOYEE_NAME_CHECK")] public string? EMPLOYEE_NAME_CHECK { get; set; }
        [JsonPropertyName("EMPLOYEE_NAME_APPROVED")] public string? EMPLOYEE_NAME_APPROVED { get; set; }
        [JsonPropertyName("STEP_EMPLOYEE_NAME")] public string? STEP_EMPLOYEE_NAME { get; set; }
        [JsonPropertyName("PR_ORGANIZATION_NAME")] public string? PR_ORGANIZATION_NAME { get; set; }
        [JsonPropertyName("POSITION_NAME")] public string? POSITION_NAME { get; set; }
        [JsonPropertyName("LIST_VIEW")] public string? LIST_VIEW { get; set; }
        [JsonPropertyName("LIST_STEP")] public string? LIST_STEP { get; set; }
        [JsonPropertyName("STEP_NOW")] public string? STEP_NOW { get; set; }
    }
}
