using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.JobTran
{
    public class Job_TranModel
    {
        [JsonPropertyName("JOB_TRAN_ID")] public string JOB_TRAN_ID { get; set; } = string.Empty;
        [JsonPropertyName("JOB_TRAN_NAME")] public string JOB_TRAN_NAME { get; set; } = string.Empty;
        [JsonPropertyName("JOB_TRAN_GROUP_ID")] public string JOB_TRAN_GROUP_ID { get; set; } = string.Empty;
        [JsonPropertyName("USER_ID")] public string USER_ID { get; set; } = string.Empty;
        [JsonPropertyName("ACTIVE")] public bool ACTIVE { get; set; }
        [JsonPropertyName("ORGANIZATION_ID")] public string ORGANIZATION_ID { get; set; } = string.Empty;
        [JsonPropertyName("IS_SHOW")] public bool IS_SHOW { get; set; }
        [JsonPropertyName("EXTRA_STRING_1")] public string EXTRA_STRING_1 { get; set; } = string.Empty;
        [JsonPropertyName("EXTRA_STRING_2")] public string EXTRA_STRING_2 { get; set; } = string.Empty;
        [JsonPropertyName("EXTRA_STRING_3")] public string EXTRA_STRING_3 { get; set; } = string.Empty;
        [JsonPropertyName("EXTRA_STRING_4")] public string EXTRA_STRING_4 { get; set; } = string.Empty;
        [JsonPropertyName("LIST_ORDER")] public decimal LIST_ORDER { get; set; }
        [JsonPropertyName("TABLE_NAME_TRAN")] public string TABLE_NAME_TRAN { get; set; } = string.Empty;
        [JsonPropertyName("DEFAULT_GUI")] public string DEFAULT_GUI { get; set; } = string.Empty;
        [JsonPropertyName("JSON_DIAGRAM")] public string JSON_DIAGRAM { get; set; } = string.Empty;
        [JsonPropertyName("IS_CANCEL_FROM_APPROVED")] public bool IS_CANCEL_FROM_APPROVED { get; set; }
        [JsonPropertyName("IS_APPROVED_FROM_CANCEL")] public bool IS_APPROVED_FROM_CANCEL { get; set; }
        [JsonPropertyName("IS_ONLY_ONE_APPROVER")] public bool IS_ONLY_ONE_APPROVER { get; set; }
        [JsonPropertyName("IS_USE_JT_BRANCH")] public bool IS_USE_JT_BRANCH { get; set; }
    }
    public class JobTranReload
    {
        public string JOB_TRAN_ID { get; set; } = string.Empty;
        public bool IS_CANCEL_FROM_APPROVED { get; set; }
        public bool IS_APPROVED_FROM_CANCEL { get; set; }
        public bool IS_ONLY_ONE_APPROVER { get; set; }
        public bool IS_USE_JT_BRANCH { get; set; }
    }
    public class JobTran_Setting
    {
        public bool IsCancelFromApproved { get; set; }
        public bool IsApprovedFromCancel { get; set; }
        public bool IsOnlyOneApprover { get; set; }
        public bool IsUserJTBranch { get; set; }
    }
}
