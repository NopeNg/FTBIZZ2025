using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Hrm.DM
{
    public class Dm_Pr_Hr_OrganizationModel
    {
        [JsonPropertyName("PR_ORGANIZATION_ID")]
        public string? PR_ORGANIZATION_ID { get; set; } = string.Empty;

        [JsonPropertyName("PR_ORGANIZATION_NAME")]
        public string? PR_ORGANIZATION_NAME { get; set; } = string.Empty;
    }

    public class PrOrgReload
    {
        public string PR_ORG_LV1_ID { get; set; } = string.Empty;
        public string PR_ORG_LV2_ID { get; set; } = string.Empty;
        public string PR_ORG_LV3_ID { get; set; } = string.Empty;
        public string PR_ORG_LV4_ID { get; set; } = string.Empty;
        public string PR_ORG_LV5_ID { get; set; } = string.Empty;
        public string PR_ORG_LV6_ID { get; set; } = string.Empty;

        public string PR_ORG_NAME_LV1 { get; set; } = string.Empty;
        public string PR_ORG_NAME_EN_LV1 { get; set; } = string.Empty;
        public string PR_ORG_NAME_OTHER_LV1 { get; set; } = string.Empty;

        public string PR_ORG_NAME_LV2 { get; set; } = string.Empty;
        public string PR_ORG_NAME_EN_LV2 { get; set; } = string.Empty;
        public string PR_ORG_NAME_OTHER_LV2 { get; set; } = string.Empty;

        public string PR_ORG_NAME_LV3 { get; set; } = string.Empty;
        public string PR_ORG_NAME_EN_LV3 { get; set; } = string.Empty;
        public string PR_ORG_NAME_OTHER_LV3 { get; set; } = string.Empty;

        public string PR_ORG_NAME_LV4 { get; set; } = string.Empty;
        public string PR_ORG_NAME_EN_LV4 { get; set; } = string.Empty;
        public string PR_ORG_NAME_OTHER_LV4 { get; set; } = string.Empty;

        public string PR_ORG_NAME_LV5 { get; set; } = string.Empty;
        public string PR_ORG_NAME_EN_LV5 { get; set; } = string.Empty;
        public string PR_ORG_NAME_OTHER_LV5 { get; set; } = string.Empty;

        public string PR_ORG_NAME_LV6 { get; set; } = string.Empty;
        public string PR_ORG_NAME_EN_LV6 { get; set; } = string.Empty;
        public string PR_ORG_NAME_OTHER_LV6 { get; set; } = string.Empty;

        public string PR_ORGANIZATION_ID { get; set; } = string.Empty;
        public string PR_ORGANIZATION_NAME { get; set; } = string.Empty;
        public string PR_PARENT_ORGANIZATION_ID { get; set; } = string.Empty;
        public string PR_LIST_PARENT_ORGANIZATION_ID { get; set; } = string.Empty;
        public string PR_LIST_CHILD_ORGANIZATION_ID { get; set; } = string.Empty;

        public string PR_ADDRESS { get; set; } = string.Empty;
        public string PR_CITY { get; set; } = string.Empty;
        public string PR_DISTRICT { get; set; } = string.Empty;
        public string PR_PHONE { get; set; } = string.Empty;
        public string PR_FAX { get; set; } = string.Empty;
        public string PR_TAX_FILE_NUMBER { get; set; } = string.Empty;

        //public string HR_PARENT_ORGANIZATION_ID { get; set; } = string.Empty;
        //public string HR_LIST_PARENT_ORGANIZATION_ID { get; set; } = string.Empty;
        //public string HR_LIST_CHILD_ORGANIZATION_ID { get; set; } = string.Empty;

        public short ACTIVE { get; set; }
        public string ORGANIZATION_ID { get; set; } = string.Empty;
        public string HR_ORGANIZATION_TYPE { get; set; } = string.Empty;

        public decimal INDEX_VIEW { get; set; }
        public string PR_ORGANIZATION_NAME_EN { get; set; } = string.Empty;
        public string PR_ORGANIZATION_NAME_OTHER { get; set; } = string.Empty;

        public string ACCOUNT_ID { get; set; } = string.Empty;
        public string INDEX_VIEW_RPT { get; set; } = string.Empty;
        public string SERVICE_LINE_ID { get; set; } = string.Empty;

        public string PR_ORGANIZATION_NOTE1 { get; set; } = string.Empty;
        public string PR_ORGANIZATION_NOTE2 { get; set; } = string.Empty;
        public string REGION_ID { get; set; } = string.Empty;
        public string PR_ORGANIZATION_SHORTNAME { get; set; } = string.Empty;

        public bool IS_CHILDREN { get; set; }
    }
}
