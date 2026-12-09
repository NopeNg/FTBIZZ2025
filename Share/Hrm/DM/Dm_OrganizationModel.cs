using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Share.Hrm.DM
{
    public class Dm_OrganizationModel
    {
        public string ORGANIZATION_ID { get; set; } = string.Empty;
        public string ORGANIZATION_NAME { get; set; } = string.Empty;
        public string ORGANIZATION_NAME_DISPLAY { get; set; } = string.Empty;
        public string PARENT_ORGANIZATION_ID { get; set; } = string.Empty;
        public string ORGANIZATION_TYPE { get; set; } = string.Empty;
        public string ADDRESS { get; set; } = string.Empty;
        public string CITY { get; set; } = string.Empty;
        public string DISTRICT { get; set; } = string.Empty;
        public string PHONE { get; set; } = string.Empty;
        public string FAX { get; set; } = string.Empty;
        public string EMAIL { get; set; } = string.Empty;
        public string TAX_FILE_NUMBER { get; set; } = string.Empty;
        public short ACTIVE { get; set; }
        public short IS_POS { get; set; }
        public short IS_SUB_PR { get; set; }
        public string ORGANIZATION_NAME_SHORT { get; set; } = string.Empty;
        public string LOGO_FILE { get; set; } = string.Empty;
    }

    public class OrgReload
    {
        public string ORGANIZATION_ID { get; set; } = string.Empty;
        public string ORGANIZATION_NAME { get; set; } = string.Empty;
        public string PARENT_ORGANIZATION_ID { get; set; } = string.Empty;
        public string ORGANIZATION_TYPE { get; set; } = string.Empty;
        public string ParentOrganizationID { get; set; } = string.Empty;
        public string ListChildOrganizationID { get; set; } = string.Empty;
        public string ListParentOrganizationID { get; set; } = string.Empty;
    }

}
