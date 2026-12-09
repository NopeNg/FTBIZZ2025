using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.JobTran
{
    public class JT_Role_SetupModel
    {
        [JsonPropertyName("PR_KEY")] public Guid PR_KEY { get; set; }
        [JsonPropertyName("JOB_TRAN_ID")] public string JOB_TRAN_ID { get; set; } = string.Empty;
        [JsonPropertyName("ROLE_ID")] public string ROLE_ID { get; set; } = string.Empty;
        [JsonPropertyName("IS_SEND_EMAIL")] public bool IS_SEND_EMAIL { get; set; }
        [JsonPropertyName("IS_SEND_FCM")] public bool IS_SEND_FCM { get; set; }
        [JsonPropertyName("IS_ZALO")] public bool IS_ZALO { get; set; }
        [JsonPropertyName("IS_WECOM")] public bool IS_WECOM { get; set; }
    }
    public class RoleSetupReload
    {
        public string ROLE_ID { get; set; } = string.Empty;
        public string JOB_TRAN_ID { get; set; } = string.Empty;
        public bool IS_SEND_EMAIL { get; set; }
        public bool IS_SEND_FCM { get; set; }
        public bool IS_ZALO { get; set; }
        public bool IS_WECOM { get; set; }
    }
    public class RoleSetupInfo
    {
        public bool IS_SEND_EMAIL { get; set; }
        public bool IS_SEND_FCM { get; set; }
        public bool IS_ZALO { get; set; }
        public bool IS_WECOM { get; set; }
    }
}
