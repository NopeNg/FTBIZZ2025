using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.JobTran
{
    public class Job_Tran_Role_AssigmentModel
    {
        [JsonPropertyName("PR_KEY")] public Guid PR_KEY { get; set; }
        [JsonPropertyName("PR_ORGANIZATION_ID")] public string PR_ORGANIZATION_ID { get; set; } = string.Empty;
        [JsonPropertyName("LIST_CHILD_PR_ORGANIZATION_ID")] public string LIST_CHILD_PR_ORGANIZATION_ID { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_ID")] public string EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("POSITION_ID")] public string POSITION_ID { get; set; } = string.Empty;
        [JsonPropertyName("ROLE_ID")] public string ROLE_ID { get; set; } = string.Empty;
        [JsonPropertyName("ACTIVE")] public short ACTIVE { get; set; }
        [JsonPropertyName("EFFECTIVE_DATE")] public DateTime EFFECTIVE_DATE { get; set; }
        [JsonPropertyName("USER_ID")] public string USER_ID { get; set; } = string.Empty;
        [JsonPropertyName("IS_VIEW")] public short IS_VIEW { get; set; }
        [JsonPropertyName("PR_ORGANIZATION_POSITION")] public string PR_ORGANIZATION_POSITION { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_LEVEL")] public string EMPLOYEE_LEVEL { get; set; } = string.Empty;
    }

    public class RoleAssigment
    {
        public string ROLE_ID { get; set; } = string.Empty;
        public string LIST_CHILD_PR_ORGANIZATION_ID { get; set; } = string.Empty;
        public decimal INDEX_VIEW { get; set; }
        public string POSITION_ID { get; set; } = string.Empty;
        public string PR_ORGANIZATION_POSITION { get; set; } = string.Empty;
        public string EMPLOYEE_ID { get; set; } = string.Empty;
        public string EMPLOYEE_NAME { get; set; } = string.Empty;

    }
}
