using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace FTSvn.Data.Entities.Auth
{
    public class Sec_UserModel
    {
        [Key][JsonPropertyName("USER_ID")] public string USER_ID { get; set; } = string.Empty;
        [JsonPropertyName("USER_GROUP_ID")] public string USER_GROUP_ID { get; set; } = string.Empty;
        [JsonPropertyName("USER_NAME")] public string USER_NAME { get; set; } = string.Empty;
        [JsonPropertyName("USER_PASSWORD")][JsonIgnore] public string USER_PASSWORD { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_ID")] public string EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("ACTIVE")] public short ACTIVE { get; set; }
        [JsonPropertyName("ORGANIZATION_ID")] public string ORGANIZATION_ID { get; set; } = string.Empty;
        [JsonPropertyName("USER_KEY")] public string USER_KEY { get; set; } = string.Empty;
        [JsonPropertyName("USER_TYPE")] public string USER_TYPE { get; set; } = string.Empty;
        [JsonPropertyName("FIRST_LOGIN")] public short FIRST_LOGIN { get; set; }
        [JsonPropertyName("CHANGEPASS_DATE")] public DateTime CHANGEPASS_DATE { get; set; }
        [JsonPropertyName("LIST_USER_GROUP")] public string LIST_USER_GROUP { get; set; } = string.Empty;
        [JsonPropertyName("PR_ORGANIZATION_LIST")] public string PR_ORGANIZATION_LIST { get; set; } = string.Empty;
        [JsonPropertyName("ROLE_ID")] public string ROLE_ID { get; set; } = string.Empty;
        /* Cột join */
        [JsonPropertyName("ADDRESS")] public string? ADDRESS { get; set; }
        [JsonPropertyName("MODULE_LIST")] public string? MODULE_LIST { get; set; }
        [JsonPropertyName("ORGANIZATION_NAME_DISPLAY")] public string? ORGANIZATION_NAME_DISPLAY { get; set; }
        [JsonPropertyName("ORGANIZATION_NAME_SHORT")] public string? ORGANIZATION_NAME_SHORT { get; set; }
        [JsonPropertyName("PARENT_ORGANIZATION_ID")] public string? PARENT_ORGANIZATION_ID { get; set; }

    }

    public class UserGroupMapping
    {
        [JsonPropertyName("USER_ID")] public string USER_ID { get; set; } = string.Empty;
        [JsonPropertyName("USER_GROUP_ID")] public string USER_GROUP_ID { get; set; } = string.Empty;
    }
    public class UserEmployeeMapping
    {
        [JsonPropertyName("USER_ID")] public string USER_ID { get; set; } = string.Empty;
        [JsonPropertyName("USER_NAME")] public string USER_NAME { get; set; } = string.Empty;
        [JsonPropertyName("USER_TYPE")] public string USER_TYPE { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_ID")] public string EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_NAME")] public string EMPLOYEE_NAME { get; set; } = string.Empty;
        [JsonPropertyName("USER_GROUP_ID")] public string USER_GROUP_ID { get; set; } = string.Empty;
        [JsonPropertyName("LIST_USER_GROUP")] public string LIST_USER_GROUP { get; set; } = string.Empty;
        /* Đơn vị */
        [JsonPropertyName("ORGANIZATION_ID")] public string ORGANIZATION_ID { get; set; } = string.Empty;
        [JsonPropertyName("ORGANIZATION_NAME")] public string ORGANIZATION_NAME { get; set; } = string.Empty;
        [JsonPropertyName("ORGANIZATION_NAME_DISPLAY")] public string ORGANIZATION_NAME_DISPLAY { get; set; } = string.Empty;
        [JsonPropertyName("ORGANIZATION_NAME_SHORT")] public string ORGANIZATION_NAME_SHORT { get; set; } = string.Empty;
        [JsonPropertyName("PARENT_ORGANIZATION_ID")] public string PARENT_ORGANIZATION_ID { get; set; } = string.Empty;
        [JsonPropertyName("ORGANIZATION_LIST")] public string ORGANIZATION_LIST { get; set; } = string.Empty;
        
        /* Phòng ban */
        [JsonPropertyName("PR_ORGANIZATION_ID")] public string PR_ORGANIZATION_ID { get; set; } = string.Empty;
        [JsonPropertyName("PR_ORGANIZATION_NAME")] public string PR_ORGANIZATION_NAME { get; set; } = string.Empty;
        [JsonPropertyName("PR_ORGANIZATION_LIST")] public string PR_ORGANIZATION_LIST { get; set; } = string.Empty;
        /* Chức vụ */
        [JsonPropertyName("POSITION_ID")] public string POSITION_ID { get; set; } = string.Empty;
        [JsonPropertyName("POSITION_NAME")] public string POSITION_NAME { get; set; } = string.Empty;
        [JsonPropertyName("SERVICE_LINE_ID")] public string SERVICE_LINE_ID { get; set; } = string.Empty;
        /* Trạng thái làm việc */
        [JsonPropertyName("EMPLOYEE_STATUS_ID")] public string EMPLOYEE_STATUS_ID { get; set; } = string.Empty;
        /* Ngày vào công ty */
        [JsonPropertyName("DATE_COMPANY")] public DateTime? DATE_COMPANY { get; set; }
        /* Email làm việc */
        [JsonPropertyName("WORK_EMAIL")] public string WORK_EMAIL { get; set; } = string.Empty;
        /* SĐT */
        [JsonPropertyName("MOBILE_PHONE")] public string MOBILE_PHONE { get; set; } = string.Empty;
        /* Đăng nhập lần đầu */
        [JsonPropertyName("FIRST_LOGIN")] public bool FIRST_LOGIN { get; set; }
        /* Cổng, cấu hình mấy bản cũ phân biệt phiên bản */
        [JsonPropertyName("IS_PORTAL")] public bool IS_PORTAL { get; set; } = true;
        [JsonPropertyName("MODULE_LIST")] public string MODULE_LIST { get; set; } = string.Empty;
        [JsonPropertyName("MY_SIGN_USER_ID")] public string MY_SIGN_USER_ID { get; set; } = string.Empty;

    }

}
