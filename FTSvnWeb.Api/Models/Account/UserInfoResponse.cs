using FirebaseAdmin.Auth;
using FTSvn.Bussiness.Cache;
using FTSvn.Data.Entities.Auth;
using Main;
using Main.Extensions;
using Main.Systems;
using Newtonsoft.Json;
using Share.Auth;
using Share.Constants;
using Share.Utilities;
using System.Data;
using static Share.Utilities.UserContext;

namespace FTSvnWeb.Api.Models.Account
{
    public class UserInfoResponse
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
        public string EMPLOYEE_STATUS_ID { get; set; } = string.Empty;
        public DateTime DATE_COMPANY { get; set; }
        public string WORK_EMAIL { get; set; } = string.Empty;
        public string MOBILE_PHONE { get; set; } = string.Empty;
        public string MY_SIGN_USER_ID { get; set; } = string.Empty;
        public string COMPANY_NAME { get; set; } = string.Empty;
        public string FTSVNCUSTOMER { get; set; } = string.Empty;
        public string ListOrganizationID { get; set; } = string.Empty;
        public string ListChildOrganizationID { get; set; } = string.Empty;
        public string HR_LIST_CHILD_ORGANIZATION_ID { get; set; } = string.Empty;
        public int ON_APP_PIN { get; set; }
        public string APP_START_PAGE { get; set; } = string.Empty;

        //public SmartOTP SMART_TOTP { get; set; } = default!;
        [JsonIgnore]
        public DataTable TableDm_Organization { get; set; } = new DataTable();
        [JsonIgnore]
        public DataTable TablePr_Hr_Organization { get; set; } = new DataTable();
        public UserInfoResponse()
        {

        }
        public UserInfoResponse(FTSMain _ftsMain , DataRow row)
        {
            if (row == null) throw new ArgumentNullException(nameof(row));
            IS_LOGIN = true;
            IsCheckSecurityNew = true;
            UserType = row["USER_TYPE"].ToString() ?? string.Empty;
            UserType =  string.IsNullOrEmpty(UserType) ? "NORMALUSER" : UserType;
            USER_ID  = row["USER_ID"].ToString() ?? string.Empty;
            USER_ID_WEB = row["USER_ID"].ToString() ?? string.Empty;
            USER_NAME = row["USER_NAME"].ToString() ?? string.Empty;
            EMPLOYEE_ID = row["EMPLOYEE_ID"].ToString() ?? string.Empty;
            EMPLOYEE_NAME = row["EMPLOYEE_NAME"].ToString() ?? string.Empty;
            IS_PORTAL = Convert.ToBoolean(row["IS_PORTAL"]);
            POSITION_ID = row["POSITION_ID"].ToString() ?? string.Empty;
            POSITION_NAME = row["POSITION_NAME"].ToString() ?? string.Empty;
            USER_GROUP_ID = row["USER_GROUP_ID"].ToString() ?? string.Empty;
            ORGANIZATION_ID = row["ORGANIZATION_ID"].ToString() ?? string.Empty;
            PARENT_ORGANIZATION_ID = row["PARENT_ORGANIZATION_ID"].ToString() ?? string.Empty;
            SERVICE_LINE_ID = row["SERVICE_LINE_ID"].ToString() ?? string.Empty;
            PR_ORGANIZATION_ID = row["PR_ORGANIZATION_ID"].ToString() ?? string.Empty;
            PR_ORGANIZATION_NAME = row["PR_ORGANIZATION_NAME"].ToString() ?? string.Empty;
            ORGANIZATION_NAME = row["ORGANIZATION_NAME_DISPLAY"].ToString() ?? string.Empty;
            ORGANIZATION_NAME_SHORT = row["ORGANIZATION_NAME_SHORT"].ToString() ?? string.Empty;
            LIST_USER_GROUP = (row["LIST_USER_GROUP"].ToString() ?? string.Empty).Replace(":", ",");
            PR_ORGANIZATION_LIST = row["PR_ORGANIZATION_LIST"].ToString() ?? string.Empty;
            MODULE_LIST = row["MODULE_LIST"].ToString() ?? string.Empty;
            FIRST_LOGIN = Convert.ToBoolean(row["FIRST_LOGIN"]);
            COMPANY_NAME = _ftsMain.systemVar.list["COMPANY_NAME"]?.ToString() ?? string.Empty;
            if(_ftsMain.systemVar.list.TryGetValue("FTSVNCUSTOMER", out object? value))
            {
                if (value != null && !string.IsNullOrEmpty(value.ToString()))
                {
                    if (Enum.TryParse(value.ToString(), out FTSvnListCustomer customer))
                    {
                        FTSVNCUSTOMER = customer.ToString();
                    }
                    else
                    {
                        FTSVNCUSTOMER = FTSvnListCustomer.ALL.ToString();
                    }
                }
                else
                {
                    FTSVNCUSTOMER = FTSvnListCustomer.ALL.ToString();
                }
            }
            ON_APP_PIN = _ftsMain.systemVar.list.GetValue<int>("ON_APP_PIN", 0);
        }
        
        public UserInfoResponse(FTSMain _ftsMain, UserInfo row)
        {
            if (row == null) 
                throw new ArgumentNullException(nameof(UserInfo));

            IS_LOGIN = true;
            IsCheckSecurityNew = true;
            UserType = UserType = string.IsNullOrWhiteSpace(row.USER_TYPE)
                ? "NORMALUSER"
                : row.USER_TYPE;
            USER_ID = string.IsNullOrWhiteSpace(row.USER_ID) ? string.Empty : row.USER_ID;
            USER_ID_WEB = USER_ID; /* Tạm thời t chưa load cột này, mặc định = USER_ID => lấy trong bảng HR_EMPLOYEE_OTHER.USER_ID_WEB */
            USER_NAME = row.USER_NAME ?? string.Empty;
            EMPLOYEE_ID = row.EMPLOYEE_ID ?? string.Empty;
            EMPLOYEE_NAME = row.EMPLOYEE_NAME ?? string.Empty;
            IS_PORTAL = row.IS_PORTAL;
            POSITION_ID = row.POSITION_ID ?? string.Empty;
            POSITION_NAME = row.POSITION_NAME ?? string.Empty;
            USER_GROUP_ID = row.USER_GROUP_ID ?? string.Empty;
            ORGANIZATION_ID = row.ORGANIZATION_ID ?? string.Empty;
            PARENT_ORGANIZATION_ID = row.PARENT_ORGANIZATION_ID ?? string.Empty;
            SERVICE_LINE_ID = row.SERVICE_LINE_ID ?? string.Empty;
            PR_ORGANIZATION_ID = row.PR_ORGANIZATION_ID ?? string.Empty;
            PR_ORGANIZATION_NAME = row.PR_ORGANIZATION_NAME ?? string.Empty;
            ORGANIZATION_NAME = row.ORGANIZATION_NAME_DISPLAY ?? string.Empty;
            ORGANIZATION_NAME_SHORT = row.ORGANIZATION_NAME_SHORT ?? string.Empty;
            LIST_USER_GROUP = (row.LIST_USER_GROUP ?? string.Empty).Replace(":", ",");
            PR_ORGANIZATION_LIST = row.PR_ORGANIZATION_LIST ?? string.Empty;
            MODULE_LIST = row.MODULE_LIST ?? string.Empty;
            FIRST_LOGIN = row.FIRST_LOGIN;
            EMPLOYEE_STATUS_ID = row?.EMPLOYEE_STATUS_ID ?? string.Empty;
            DATE_COMPANY = row?.DATE_COMPANY ?? DateTime.MinValue;
            WORK_EMAIL = row?.WORK_EMAIL ?? string.Empty;
            MOBILE_PHONE = row?.MOBILE_PHONE ?? string.Empty;
            COMPANY_NAME = _ftsMain.systemVar.list["COMPANY_NAME"]?.ToString() ?? string.Empty;
            if (_ftsMain.systemVar.list.TryGetValue("FTSVNCUSTOMER", out object? value))
            {
                if (value != null && !string.IsNullOrEmpty(value.ToString()))
                {
                    if (Enum.TryParse(value.ToString(), out FTSvnListCustomer customer))
                    {
                        FTSVNCUSTOMER = customer.ToString();
                    }
                    else
                    {
                        FTSVNCUSTOMER = FTSvnListCustomer.ALL.ToString();
                    }
                }
                else
                {
                    FTSVNCUSTOMER = FTSvnListCustomer.ALL.ToString();
                }
            }
            ON_APP_PIN = _ftsMain.systemVar.list.GetValue<int>("ON_APP_PIN", 0);
        }
        public static async Task<UserInfoResponse> SetUserInfoResponse(FTSMain _ftsMain, UserEmployeeMapping m)
        {
            if (m == null)
                throw new ArgumentNullException(nameof(UserInfo));

            UserInfoResponse userInfo = new UserInfoResponse()
            {
                IS_LOGIN = true,
                IsCheckSecurityNew = true,
                UserType = string.IsNullOrWhiteSpace(m.USER_TYPE) ? "NORMALUSER" : m.USER_TYPE,
                USER_ID = string.IsNullOrWhiteSpace(m.USER_ID) ? string.Empty : m.USER_ID,
                USER_ID_WEB = string.IsNullOrWhiteSpace(m.USER_ID) ? string.Empty : m.USER_ID, /* Tạm thời t chưa load cột này, mặc định = USER_ID => lấy trong bảng HR_EMPLOYEE_OTHER.USER_ID_WEB */
                USER_NAME = m.USER_NAME ?? string.Empty,
                EMPLOYEE_ID = m.EMPLOYEE_ID ?? string.Empty,
                EMPLOYEE_NAME = m.EMPLOYEE_NAME ?? string.Empty,
                IS_PORTAL = m.IS_PORTAL,
                POSITION_ID = m.POSITION_ID ?? string.Empty,
                POSITION_NAME = m.POSITION_NAME ?? string.Empty,
                USER_GROUP_ID = m.USER_GROUP_ID ?? string.Empty,
                ORGANIZATION_ID = m.ORGANIZATION_ID ?? string.Empty,
                PARENT_ORGANIZATION_ID = m.PARENT_ORGANIZATION_ID ?? string.Empty,
                SERVICE_LINE_ID = m.SERVICE_LINE_ID ?? string.Empty,
                PR_ORGANIZATION_ID = m.PR_ORGANIZATION_ID ?? string.Empty,
                PR_ORGANIZATION_NAME = m.PR_ORGANIZATION_NAME ?? string.Empty,
                ORGANIZATION_NAME = m.ORGANIZATION_NAME_DISPLAY ?? string.Empty,
                ORGANIZATION_NAME_SHORT = m.ORGANIZATION_NAME_SHORT ?? string.Empty,
                LIST_USER_GROUP = (m.LIST_USER_GROUP ?? string.Empty).Replace(":", ","),
                PR_ORGANIZATION_LIST = m.PR_ORGANIZATION_LIST ?? string.Empty,
                MODULE_LIST = m.MODULE_LIST ?? string.Empty,
                FIRST_LOGIN = m.FIRST_LOGIN,
                EMPLOYEE_STATUS_ID = m?.EMPLOYEE_STATUS_ID ?? string.Empty,
                DATE_COMPANY = m?.DATE_COMPANY ?? DateTime.MinValue,
                WORK_EMAIL = m?.WORK_EMAIL ?? string.Empty,
                MOBILE_PHONE = m?.MOBILE_PHONE ?? string.Empty,
                MY_SIGN_USER_ID = m?.MY_SIGN_USER_ID ?? string.Empty,
                COMPANY_NAME = _ftsMain.systemVar.list["COMPANY_NAME"]?.ToString() ?? string.Empty,
                ON_APP_PIN = _ftsMain.systemVar.list.GetValue<int>("ON_APP_PIN", 0),
                APP_START_PAGE = _ftsMain.systemVar.list.GetValue<string>("APP_START_PAGE"),
            };
            var userState = await PermissionCache.GetUserState(new UserContext.UserState
            {
                UserId = userInfo.USER_ID,
                EmployeeId = userInfo.EMPLOYEE_ID,
                EmployeeName = userInfo.EMPLOYEE_NAME,
                OrgId = userInfo.ORGANIZATION_ID,
                ParentOrgID = userInfo.PARENT_ORGANIZATION_ID,
                PrOrgId = userInfo.PR_ORGANIZATION_ID,
                ListPrOrgID = userInfo.PR_ORGANIZATION_LIST,
                UserGroupId = userInfo.USER_GROUP_ID,
                ListUserGroup = userInfo.LIST_USER_GROUP,
                ModuleList = userInfo.MODULE_LIST,
                MappingEmployee = m,
            });
            /* nạp lại dữ liệu vừa tính toán */
            {
                userInfo.LIST_USER_GROUP = userState.ListUserGroup;
                userInfo.PARENT_ORGANIZATION_ID = userState.ParentOrgID; 
                userInfo.ListOrganizationID = userState.ListOrgID;
                userInfo.ListChildOrganizationID = userState.ListChildOrgID;
                userInfo.PR_ORGANIZATION_LIST = userState.ListPrOrgID;
                userInfo.HR_LIST_CHILD_ORGANIZATION_ID = userState.ListChildPrOrgID;
                userInfo.MODULE_LIST = userState.ModuleList; 
            }

            if (_ftsMain.systemVar.list.TryGetValue("FTSVNCUSTOMER", out object? value))
            {
                if (value != null && !string.IsNullOrEmpty(value.ToString()))
                {
                    if (Enum.TryParse(value.ToString(), out FTSvnListCustomer customer))
                    {
                        userInfo.FTSVNCUSTOMER = customer.ToString();
                    }
                    else
                    {
                        userInfo.FTSVNCUSTOMER = FTSvnListCustomer.ALL.ToString();
                    }
                }
                else
                {
                    userInfo.FTSVNCUSTOMER = FTSvnListCustomer.ALL.ToString();
                }
            }
            return userInfo;
        }
    }
}
