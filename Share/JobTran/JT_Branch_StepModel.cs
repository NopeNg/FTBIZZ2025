using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.JobTran
{
    public class JT_Branch_StepModel
    {
        [JsonPropertyName("PR_KEY")] public Guid PR_KEY { get; set; }
        [JsonPropertyName("BRANCH_ID")] public string BRANCH_ID { get; set; } = string.Empty;
        [JsonPropertyName("STEP_STATUS")] public string STEP_STATUS { get; set; } = string.Empty;
        [JsonPropertyName("ROLE_ID")] public string ROLE_ID { get; set; } = string.Empty;
        [JsonPropertyName("STEP_TYPE")] public string STEP_TYPE { get; set; } = string.Empty;
        [JsonPropertyName("LIST_ORDER")] public int LIST_ORDER { get; set; }
        [JsonPropertyName("IS_OVER_STEP")] public bool IS_OVER_STEP { get; set; }
        [JsonPropertyName("IS_DEFAUT")] public bool IS_DEFAUT { get; set; }
        [JsonPropertyName("IS_ACTIVE")] public bool IS_ACTIVE { get; set; }
        [JsonPropertyName("IS_REQUIRE")] public bool IS_REQUIRE { get; set; }
        [JsonPropertyName("IS_SEND_EMAIL")] public bool IS_SEND_EMAIL { get; set; }
        [JsonPropertyName("IS_SEND_FCM")] public bool IS_SEND_FCM { get; set; }
        [JsonPropertyName("IS_ZALO")] public bool IS_ZALO { get; set; }
        [JsonPropertyName("IS_WECOM")] public bool IS_WECOM { get; set; }
        [JsonPropertyName("LIST_EMAIL_CC")] public string LIST_EMAIL_CC { get; set; } = string.Empty;
        [JsonPropertyName("IS_ATTACH_FILE")] public bool IS_ATTACH_FILE { get; set; }
    }

    public class BranchStepReload
    {
        public string BRANCH_ID { get; set; } = string.Empty;
        public string STEP_STATUS { get; set; } = string.Empty;
        public string ROLE_ID { get; set; } = string.Empty;
        public string STEP_TYPE { get; set; } = string.Empty;
        public int LIST_ORDER { get; set; }
        public bool IS_OVER_STEP { get; set; }
        public bool IS_DEFAUT { get; set; }
        public bool IS_ACTIVE { get; set; }
        public bool IS_REQUIRE { get; set; }
        public bool IS_SEND_EMAIL { get; set; }
        public bool IS_SEND_FCM { get; set; }
        public bool IS_ZALO { get; set; }
        public bool IS_WECOM { get; set; }
        public string LIST_EMAIL_CC { get; set; } = string.Empty;
        public bool IS_ATTACH_FILE { get; set; }

    }
    /// <summary>
    /// Dto này dùng cho mục đích tạo cấp duyệt.
    /// </summary>
    public class BranchStep
    {
        public string RoleId { get; set; } = string.Empty;
        public string StepId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public bool IsOverStep { get; set; }
        public bool IsDefault { get; set; }
        public bool IsActive { get; set; }
        public bool IsRequire { get; set; }
        public bool IsSendEmail { get; set; }
        public bool IsSendFCM { get; set; }
        public bool IsZalo { get; set; }
        public bool IsWecom { get; set; }
        public string EmailCc { get; set; } = string.Empty;
        public bool IsAttachFile { get; set; }

    }
}
