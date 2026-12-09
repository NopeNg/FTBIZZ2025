using System.Data;

namespace FTSvnWeb.Server.Models.Account
{
    public class UserInfoRes
    {
        public bool IS_LOGIN { get; set; } = true;
        public bool IsCheckSecurityNew { get; set; } = true;
        public string UserType { get; set; } = string.Empty;
        public string USER_ID { get; set; } = string.Empty;
        public string USER_ID_WEB { get; set; } = string.Empty;
        public string USER_NAME { get; set; } = string.Empty;
        public string EMPLOYEE_ID { get; set; } = string.Empty;
        public string EMPLOYEE_NAME { get; set; } = string.Empty;
        public bool IS_PORTAL { get; set; } = true;
        public string POSITION_ID { get; set; } = string.Empty;
        public string POSITION_NAME { get; set; } = string.Empty;
        public string USER_GROUP_ID { get; set; } = string.Empty;
        public string ORGANIZATION_ID { get; set; } = string.Empty;
        public string PARENT_ORGANIZATION_ID { get; set; } = string.Empty;
        public string SERVICE_LINE_ID { get; set; } = string.Empty;
        public string PR_ORGANIZATION_ID { get; set; } = string.Empty;
        public string PR_ORGANIZATION_NAME { get; set; } = string.Empty;
        public string ORGANIZATION_NAME { get; set; } = string.Empty;
        public string ORGANIZATION_NAME_SHORT { get; set; } = string.Empty;
        public string LIST_USER_GROUP { get; set; } = string.Empty;
        public string PR_ORGANIZATION_LIST { get; set; } = string.Empty;
        public string MODULE_LIST { get; set; } = string.Empty;
        public bool FIRST_LOGIN { get; set; } = false;
        public string COMPANY_NAME { get; set; } = string.Empty;
        public string FTSVNCUSTOMER { get; set; } = string.Empty;
        public string ListOrganizationID { get; set; } = string.Empty;
        public string ListChildOrganizationID { get; set; } = string.Empty;
        public string HR_LIST_CHILD_ORGANIZATION_ID { get; set; } = string.Empty;
        //public stirng TableDm_Organization { get; set; } = new DataTable();
        //public DataTable TablePr_Hr_Organization { get; set; } = new DataTable();
    }
}
