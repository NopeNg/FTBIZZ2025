using FTSvnWeb.Server.Base.Singleton;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Data;
using System.Text.Json.Serialization;
using static FTSvnWeb.Server.Base.Singleton.UserData;
namespace FTSvnWeb.Server.Base.Scoped
{
    public class SessionService
    {
        //[JsonIgnore]
        //private LanguageService _languageService;
        //public SessionService(LanguageService languageService)
        //{
        //    // Tùy chọn: Khởi tạo các cột cho DataTable tại đây nếu cần.
        //    // Dm_Job_Tran.Columns.Add("Id", typeof(int));
        //    // Dm_Job_Tran.Columns.Add("JobTitle", typeof(string));
        //    _languageService = languageService;
        //}

        public string SessionId { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public DateTime Expiry { get; set; } = new DateTime(1, 1, 1);
        public bool Is_Login { get; set; } = false;
        public string lang { get; set; } = string.Empty;
        public string LanguageList { get; set; } = string.Empty;
        public string timeout { get; set; } = string.Empty;
        public string USER_ID { get; set; } = string.Empty;
        public string USER_NAME { get; set; } = string.Empty;
        public string USER_TYPE { get; set; } = string.Empty;
        public string USER_GROUP_ID { get; set; } = string.Empty;
        public string LIST_USER_GROUP { get; set; } = string.Empty;
        public string COMPANY_NAME { get; set; } = string.Empty;
        public string EMPLOYEE_ID { get; set; } = string.Empty;
        public string EMPLOYEE_NAME { get; set; } = string.Empty;
        public string ORGANIZATION_ID { get; set; } = string.Empty;
        public string ORGANIZATION_NAME { get; set; } = string.Empty;
        public string ORGANIZATION_NAME_SHORT { get; set; } = string.Empty;
        public string ORGANIZATION_LIST { get; set; } = string.Empty;
        public string PR_ORGANIZATION_ID { get; set; } = string.Empty;
        public string PR_ORGANIZATION_NAME { get; set; } = string.Empty;
        public string PR_ORGANIZATION_LIST { get; set; } = string.Empty;
        public string POSITION_ID { get; set; } = string.Empty;
        public string POSITION_NAME { get; set; } = string.Empty;
        public string FTSVNCUSTOMER { get; set; } = string.Empty;
        public string MENU_ID { get; set; } = string.Empty;
        public string SEF_URL { get; set; } = string.Empty;
        public string DEFAULT_GUI { get; set; } = string.Empty;
        public string LOGIN_TYPE { get; set; } = string.Empty;
        public string LOGIN_MAIL { get; set; } = string.Empty;
        public string RefreshJobTran { get; set; } = string.Empty;
        public Dictionary<string, MenuAccess> AccessUrl { get; set; } = new Dictionary<string, MenuAccess>();

        //public DataTable Dm_Job_Tran { get; set; } = new DataTable();


        public void Set(SessionData sessionData)
        {
            //SessionId = sessionData.SessionId;
            //Token = sessionData.Token;
            USER_ID = sessionData.USER_ID;
            USER_NAME = sessionData.USER_NAME;
            USER_TYPE = sessionData.USER_TYPE;
            USER_GROUP_ID = sessionData.USER_GROUP_ID;
            LIST_USER_GROUP = sessionData.LIST_USER_GROUP;
            COMPANY_NAME = sessionData.COMPANY_NAME;
            EMPLOYEE_ID = sessionData.EMPLOYEE_ID;
            EMPLOYEE_NAME = sessionData.EMPLOYEE_NAME;
            ORGANIZATION_ID = sessionData.ORGANIZATION_ID;
            ORGANIZATION_NAME = sessionData.ORGANIZATION_NAME;
            ORGANIZATION_NAME_SHORT = sessionData.ORGANIZATION_NAME_SHORT;
            ORGANIZATION_LIST = sessionData.ORGANIZATION_LIST;
            PR_ORGANIZATION_ID = sessionData.PR_ORGANIZATION_ID;
            PR_ORGANIZATION_NAME = sessionData.PR_ORGANIZATION_NAME;
            PR_ORGANIZATION_LIST = sessionData.PR_ORGANIZATION_LIST;
            POSITION_ID = sessionData.POSITION_ID;
            POSITION_NAME = sessionData.POSITION_NAME;
            FTSVNCUSTOMER = sessionData.FTSVNCUSTOMER;
            AccessUrl = sessionData.AccessUrl;
            /* Riêng lang thì không gán */
            //lang = sessionData.LANGUAGE;
        }

        public void Clear()
        {
            Is_Login = false;
            Token = string.Empty;
            Expiry = new DateTime(1, 1, 1);
            lang = string.Empty;
            LanguageList = string.Empty;
            timeout = string.Empty;
            USER_ID = string.Empty;
            USER_NAME = string.Empty;
            USER_TYPE = string.Empty;
            USER_GROUP_ID = string.Empty;
            LIST_USER_GROUP = string.Empty;
            COMPANY_NAME = string.Empty;
            EMPLOYEE_ID = string.Empty;
            EMPLOYEE_NAME = string.Empty;
            ORGANIZATION_ID = string.Empty;
            ORGANIZATION_NAME = string.Empty;
            ORGANIZATION_NAME_SHORT = string.Empty;
            ORGANIZATION_LIST = string.Empty;
            PR_ORGANIZATION_ID = string.Empty;
            PR_ORGANIZATION_NAME = string.Empty;
            PR_ORGANIZATION_LIST = string.Empty;
            POSITION_ID = string.Empty;
            POSITION_NAME = string.Empty;
            FTSVNCUSTOMER = string.Empty;
            MENU_ID = string.Empty;
            SEF_URL = string.Empty;
            DEFAULT_GUI = string.Empty;
            LOGIN_TYPE = string.Empty;
            LOGIN_MAIL = string.Empty;
            RefreshJobTran = string.Empty;
            AccessUrl = new Dictionary<string, MenuAccess>();
        }

    }
}
