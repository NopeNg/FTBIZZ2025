using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Incosaf
{
    public class List_Pr_Organization_PerModel
    {
        [JsonPropertyName("PR_ORGANIZATION_ID")]
        public string? PR_ORGANIZATION_ID { get; set; } = string.Empty;

        [JsonPropertyName("PR_ORGANIZATION_NAME")]
        public string? PR_ORGANIZATION_NAME { get; set; } = string.Empty;

        [JsonIgnore]
        public string? PrOrganizationId
        {
            get => PR_ORGANIZATION_ID;
            set => PR_ORGANIZATION_ID = value;
        }

        [JsonIgnore]
        public string? PrOrganizationName
        {
            get => PR_ORGANIZATION_NAME;
            set => PR_ORGANIZATION_NAME = value;
        }
    }
}
