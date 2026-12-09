using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace FTSvn.Data.Entities.Hrm.Hr
{
    [Table("HR_EMPLOYEE_SIGN")]
    public class Hr_Employee_Sign
    {
        [Key]
        [Column("EMPLOYEE_ID")]
        [JsonPropertyName("EMPLOYEE_ID")]
        public string EMPLOYEE_ID { get; set; } = string.Empty;

        [Column("EMPLOYEE_SIGN")]
        [JsonPropertyName("EMPLOYEE_SIGN")]
        public object? EMPLOYEE_SIGN { get; set; } = string.Empty;

        [Column("SIGN_NOTE")]
        [JsonPropertyName("SIGN_NOTE")]
        public string SIGN_NOTE { get; set; } = string.Empty;

        [Column("EMPLOYEE_SIGN_PATH")]
        [JsonPropertyName("EMPLOYEE_SIGN_PATH")]
        public string EMPLOYEE_SIGN_PATH { get; set; } = string.Empty;

        [Column("IS_EDIT")]
        [JsonPropertyName("IS_EDIT")]
        public bool IS_EDIT { get; set; } = true;

        [Column("CERT_ALIAS_2ID")]
        [JsonPropertyName("CERT_ALIAS_2ID")]
        public string CERT_ALIAS_2ID { get; set; } = string.Empty;

        [Column("IS_ACTIVE_2ID")]
        [JsonPropertyName("IS_ACTIVE_2ID")]
        public short IS_ACTIVE_2ID { get; set; } = 0;

        [Column("EXPIRE_DATE")]
        [JsonPropertyName("EXPIRE_DATE")]
        public DateTime? EXPIRE_DATE { get; set; }

        [Column("MY_SIGN_USER_ID")]
        [JsonPropertyName("MY_SIGN_USER_ID")]
        public string MY_SIGN_USER_ID { get; set; } = string.Empty;
    }
}
