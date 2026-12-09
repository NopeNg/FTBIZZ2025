using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Hrm.Hr
{
    public class Hr_Doc_FilestreamModel
    {
        [Key][JsonPropertyName("PR_KEY")] public Guid PR_KEY { get; set; }
        [JsonPropertyName("FR_KEY")] public Guid FR_KEY { get; set; } = Guid.Empty;
        [JsonPropertyName("DOCUMENT_TYPE_ID")] public string DOCUMENT_TYPE_ID { get; set; } = string.Empty;
        [JsonPropertyName("DOCUMENT_ID")] public string DOCUMENT_ID { get; set; } = string.Empty;
        [JsonPropertyName("DATE_CREATE")] public DateTime DATE_CREATE { get; set; } = DateTime.Now;
        [JsonPropertyName("DATE_MODIFI")] public DateTime DATE_MODIFI { get; set; } = DateTime.Now;
        [JsonPropertyName("EMPLOYEE_ID")] public string EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("DOCUMENT_NAME")] public string DOCUMENT_NAME { get; set; } = string.Empty;
        [JsonPropertyName("SYSTEM_NUMBER")] public int SYSTEM_NUMBER { get; set; }
        [JsonPropertyName("SYSTEM_FILE")] public object? SYSTEM_FILE { get; set; }
        [JsonPropertyName("FILE_TYPE")] public string FILE_TYPE { get; set; } = string.Empty;
        [JsonPropertyName("USER_ID")] public string USER_ID { get; set; } = string.Empty;
        [JsonPropertyName("ACTIVE")] public short ACTIVE { get; set; } = 1;
        [JsonPropertyName("NAME_FILE")] public string NAME_FILE { get; set; } = string.Empty;
        [JsonPropertyName("TBL_NAME")] public string TBL_NAME { get; set; } = string.Empty;
        [JsonPropertyName("PR_ORGANIZATION_ID")] public string PR_ORGANIZATION_ID { get; set; } = string.Empty;
        [JsonPropertyName("DATE_DOCUMENT")] public string DATE_DOCUMENT { get; set; } = string.Empty;
        [JsonPropertyName("DATE_NOTE")] public string DATE_NOTE { get; set; } = string.Empty;
        [JsonPropertyName("COMMENT")] public string COMMENT { get; set; } = string.Empty;
        [JsonPropertyName("COMMENT_EX1")] public string COMMENT_EX1 { get; set; } = string.Empty;
        [JsonPropertyName("COMMENT_EX2")] public string COMMENT_EX2 { get; set; } = string.Empty;
        [JsonPropertyName("COMMENT_EX3")] public string COMMENT_EX3 { get; set; } = string.Empty;
        [JsonPropertyName("NAME_FILE_FTP")] public string NAME_FILE_FTP { get; set; } = string.Empty;
    }

    public class FileStreamDto
    {
        [Key][JsonPropertyName("PR_KEY")] public Guid PR_KEY { get; set; }
        [JsonPropertyName("FR_KEY")] public Guid FR_KEY { get; set; } = Guid.Empty;
        [JsonPropertyName("DOCUMENT_TYPE_ID")] public string DOCUMENT_TYPE_ID { get; set; } = string.Empty;
        [JsonPropertyName("NAME_FILE")] public string NAME_FILE { get; set; } = string.Empty;
        [JsonPropertyName("FILE_TYPE")] public string FILE_TYPE { get; set; } = string.Empty;
        [JsonPropertyName("NAME_FILE_FTP")] public string NAME_FILE_FTP { get; set; } = string.Empty;
    }
}
