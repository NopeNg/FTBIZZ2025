using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.JobTran
{
    public class JT_FileAttachModel
    {
        [JsonPropertyName("PR_KEY")] public Guid PR_KEY { get; set; }
        [JsonPropertyName("FR_KEY")] public Guid FR_KEY { get; set; } = Guid.Empty;
        [JsonPropertyName("FR_KEY_REFERENCE")] public string FR_KEY_REFERENCE { get; set; } = string.Empty;
        [JsonPropertyName("JOB_TRAN_ID")] public string JOB_TRAN_ID { get; set; } = string.Empty;
        [JsonPropertyName("JOB_RQ_ATTACH_DATE")] public DateTime JOB_RQ_ATTACH_DATE { get; set; } = DateTime.Now;
        [JsonPropertyName("JOB_RQ_ATTACH_COMMENT")] public string JOB_RQ_ATTACH_COMMENT { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_ID")] public string EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("FILE_NAME")] public string FILE_NAME { get; set; } = string.Empty;
        [JsonPropertyName("FILE_NAME_PATH")] public string FILE_NAME_PATH { get; set; } = string.Empty;
        /* Trường FILE_NAME_ATTACH bỏ để rỗng do lưu file sẽ nặng  */
        [JsonPropertyName("FILE_NAME_ATTACH")] public object? FILE_NAME_ATTACH { get; set; } = string.Empty;
        [JsonPropertyName("USER_ID")] public string USER_ID { get; set; } = string.Empty;
        [JsonPropertyName("ORGANIZATION_ID")] public string ORGANIZATION_ID { get; set; } = string.Empty;
        [JsonPropertyName("ACTIVE")] public bool ACTIVE { get; set; } = true;
        [JsonPropertyName("IS_VIEW")] public bool IS_VIEW { get; set; } = false;
        [JsonPropertyName("DOWNLOAD")] public string DOWNLOAD { get; set; } = string.Empty;
        [JsonPropertyName("DESCRIPTION")] public string DESCRIPTION { get; set; } = string.Empty;
    }
}
