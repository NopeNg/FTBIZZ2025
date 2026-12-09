using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Hrm.DM
{
    [Table("DM_PR_HR_ORGANIZATION")]
    public class Dm_Pr_Hr_Organization
    {
        [Key]
        public string? PR_ORGANIZATION_ID { get; set; }
        public string? PR_ORGANIZATION_NAME { get; set; }
        public string? PR_PARENT_ORGANIZATION_ID { get; set; }
        public string? PR_LIST_PARENT_ORGANIZATION_ID { get; set; }
        public string? PR_LIST_CHILD_ORGANIZATION_ID { get; set; }
        public string? PR_ADDRESS { get; set; }
        public string? PR_CITY { get; set; }
        public string? PR_DISTRICT { get; set; }
        public string? PR_PHONE { get; set; }
        public string? PR_FAX { get; set; }
        public string? PR_TAX_FILE_NUMBER { get; set; }
        public string? HR_PARENT_ORGANIZATION_ID { get; set; }
        public string? HR_LIST_PARENT_ORGANIZATION_ID { get; set; }
        public string? HR_LIST_CHILD_ORGANIZATION_ID { get; set; }
        public short ACTIVE { get; set; }
        public string? USER_ID { get; set; }
        public string? ORGANIZATION_ID { get; set; }
        public string? HR_ORGANIZATION_TYPE { get; set; }
        public decimal INDEX_VIEW { get; set; }
        public string? PR_ORGANIZATION_NAME_EN { get; set; }
        public string? PR_ORGANIZATION_NAME_OTHER { get; set; }
        public string? ACCOUNT_ID { get; set; }
        public string? INDEX_VIEW_RPT { get; set; }
        public string? SERVICE_LINE_ID { get; set; }
        public string? PR_ORGANIZATION_NOTE1 { get; set; }
        public string? PR_ORGANIZATION_NOTE2 { get; set; }
        public string? REGION_ID { get; set; }
        public string? PR_ORGANIZATION_SHORTNAME { get; set; }
    }
}
