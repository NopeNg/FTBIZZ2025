using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.JobTran
{
    public class JT_BranchModel
    {
        [JsonPropertyName("BRANCH_ID")] 
        public string BRANCH_ID { get; set; } = string.Empty;
        [JsonPropertyName("BRANCH_NAME")] 
        public string BRANCH_NAME { get; set; } = string.Empty;
        [JsonPropertyName("JOB_TRAN_ID")] 
        public string JOB_TRAN_ID { get; set; } = string.Empty;
        [JsonPropertyName("BRANCH_ORDER")] 
        public int BRANCH_ORDER { get; set; }
        [JsonPropertyName("DESCRIPTION")] 
        public string DESCRIPTION { get; set; } = string.Empty;
        [JsonPropertyName("BRANCH_RULES")] 
        public string BRANCH_RULES { get; set; } = string.Empty;
        [JsonPropertyName("CONDITION")] 
        public string CONDITION { get; set; } = string.Empty;
        [JsonPropertyName("LINQ_CONDITION")]
        public string LINQ_CONDITION { get; set; } = string.Empty;
        [JsonPropertyName("ACTIVE")] 
        public bool ACTIVE { get; set; }
    }

    public class BranchRule
    {
        public string BranchId { get; set; } = string.Empty;
        public string JobTranId { get; set; } = string.Empty;
        public int BranchOrder { get; set; }
        public string Condition { get; set; } = string.Empty;
        public string ConditionLinq { get; set; } = string.Empty;
    }
}
