using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Share.Hrm.Hr
{
    [Table("HR_EMPLOYEE_INFO_VIEW")]
    public class Hr_Employee_Info_ViewModel
    {
        [Key]
        [JsonPropertyName("EMPLOYEE_ID")]
        public string? EMPLOYEE_ID { get; set; }

        [JsonPropertyName("WORKDAY_ID")]
        public string? WORKDAY_ID { get; set; }

        [JsonPropertyName("FIRST_NAME")]
        public string? FIRST_NAME { get; set; }

        [JsonPropertyName("LAST_NAME")]
        public string? LAST_NAME { get; set; }

        [JsonPropertyName("EMPLOYEE_NAME")]
        public string? EMPLOYEE_NAME { get; set; }

        [JsonPropertyName("SEX")]
        public string? SEX { get; set; }

        [JsonPropertyName("DOB")]
        public DateTime? DOB { get; set; }

        [JsonPropertyName("BIRTH_PLACE")]
        public string? BIRTH_PLACE { get; set; }

        [JsonPropertyName("ORIGIN_PLACE")]
        public string? ORIGIN_PLACE { get; set; }

        [JsonPropertyName("ORIGIN_CITY")]
        public string? ORIGIN_CITY { get; set; }

        [JsonPropertyName("IDENTITY_NO")]
        public string? IDENTITY_NO { get; set; }

        [JsonPropertyName("IDENTITY_ISSUE_DATE")]
        public DateTime? IDENTITY_ISSUE_DATE { get; set; }

        [JsonPropertyName("IDENTITY_ISSUE_PLACE")]
        public string? IDENTITY_ISSUE_PLACE { get; set; }

        [JsonPropertyName("PASSPORT_NO")]
        public string? PASSPORT_NO { get; set; }

        [JsonPropertyName("PASSPORT_ISSUE_DATE")]
        public DateTime? PASSPORT_ISSUE_DATE { get; set; }

        [JsonPropertyName("PASSPORT_EXPIRE_DATE")]
        public DateTime? PASSPORT_EXPIRE_DATE { get; set; }

        [JsonPropertyName("PASSPORT_ISSUE_PLACE")]
        public string? PASSPORT_ISSUE_PLACE { get; set; }

        [JsonPropertyName("SOCIAL_BOOK_NO")]
        public string? SOCIAL_BOOK_NO { get; set; }

        [JsonPropertyName("SOCIAL_BOOK_ISSUE_DATE")]
        public DateTime? SOCIAL_BOOK_ISSUE_DATE { get; set; }

        [JsonPropertyName("SOCIAL_BOOK_ISSUE_PLACE")]
        public string? SOCIAL_BOOK_ISSUE_PLACE { get; set; }

        [JsonPropertyName("BANK_ACCOUNT_NO")]
        public string? BANK_ACCOUNT_NO { get; set; }

        [JsonPropertyName("BANK_NAME")]
        public string? BANK_NAME { get; set; }

        [JsonPropertyName("BANK_BRANCH")]
        public string? BANK_BRANCH { get; set; }

        [JsonPropertyName("MARITAL_STATUS_ID")]
        public string? MARITAL_STATUS_ID { get; set; }

        [JsonPropertyName("FAMILY_ORIGIN_ID")]
        public string? FAMILY_ORIGIN_ID { get; set; }

        [JsonPropertyName("EMPLOYEE_ORIGIN_ID")]
        public string? EMPLOYEE_ORIGIN_ID { get; set; }

        [JsonPropertyName("ETHNICS_ID")]
        public string? ETHNICS_ID { get; set; }

        [JsonPropertyName("RELIGION_ID")]
        public string? RELIGION_ID { get; set; }

        [JsonPropertyName("NATIONALITY_ID")]
        public string? NATIONALITY_ID { get; set; }

        [JsonPropertyName("HOME_PHONE")]
        public string? HOME_PHONE { get; set; }

        [JsonPropertyName("WORK_PHONE")]
        public string? WORK_PHONE { get; set; }

        [JsonPropertyName("MOBILE_PHONE")]
        public string? MOBILE_PHONE { get; set; }

        [JsonPropertyName("PERSONAL_EMAIL")]
        public string? PERSONAL_EMAIL { get; set; }

        [JsonPropertyName("WORK_EMAIL")]
        public string? WORK_EMAIL { get; set; }

        [JsonPropertyName("YAHOO_ID")]
        public string? YAHOO_ID { get; set; }

        [JsonPropertyName("SKYPE_ID")]
        public string? SKYPE_ID { get; set; }

        [JsonPropertyName("PERSONAL_TAXCODE")]
        public string? PERSONAL_TAXCODE { get; set; }

        [JsonPropertyName("PERSONAL_TAXCODE_DATE")]
        public DateTime? PERSONAL_TAXCODE_DATE { get; set; }

        [JsonPropertyName("PERSONAL_TAXCODE_PLACE")]
        public string? PERSONAL_TAXCODE_PLACE { get; set; }

        [JsonPropertyName("WORK_DATE_START")]
        public DateTime? WORK_DATE_START { get; set; }

        [JsonPropertyName("DATE_COMPANY")]
        public DateTime? DATE_COMPANY { get; set; }

        [JsonPropertyName("DATE_GROUP_COMPANY")]
        public DateTime? DATE_GROUP_COMPANY { get; set; }

        [JsonPropertyName("ACCEPT_STATUS")]
        public string? ACCEPT_STATUS { get; set; }

        [JsonPropertyName("COMMENTS_ACCEPT")]
        public string? COMMENTS_ACCEPT { get; set; }

        [JsonPropertyName("EMPLOYEE_NAME_OTHER")]
        public string? EMPLOYEE_NAME_OTHER { get; set; }

        [JsonPropertyName("CANDIDATES_ID")]
        public string? CANDIDATES_ID { get; set; }

        [JsonPropertyName("ORGANIZATION_ID")]
        public string? ORGANIZATION_ID { get; set; }

        [JsonPropertyName("START_DATE_POSITION")]
        public DateTime? START_DATE_POSITION { get; set; }

        [JsonPropertyName("START_DATE_STATUS")]
        public DateTime? START_DATE_STATUS { get; set; }

        [JsonPropertyName("EMPLOYEE_STATUS_DATE")]
        public DateTime? EMPLOYEE_STATUS_DATE { get; set; }

        [JsonPropertyName("START_DATE_CONTRACT")]
        public DateTime? START_DATE_CONTRACT { get; set; }

        [JsonPropertyName("EMPLOYEE_STATUS_ID")]
        public string? EMPLOYEE_STATUS_ID { get; set; }

        [JsonPropertyName("CONTRACT_TYPE_ID")]
        public string? CONTRACT_TYPE_ID { get; set; }

        [JsonPropertyName("INFO_EXTRA_STRING_1")]
        public string? INFO_EXTRA_STRING_1 { get; set; }

        [JsonPropertyName("INFO_EXTRA_STRING_2")]
        public string? INFO_EXTRA_STRING_2 { get; set; }

        [JsonPropertyName("INFO_EXTRA_STRING_3")]
        public string? INFO_EXTRA_STRING_3 { get; set; }

        [JsonPropertyName("ACTIVE")]
        public short? ACTIVE { get; set; }

        [JsonPropertyName("REC_CHANNEL_ID")]
        public string? REC_CHANNEL_ID { get; set; }

        [JsonPropertyName("REC_CHANNEL_DETAIL")]
        public string? REC_CHANNEL_DETAIL { get; set; }

        [JsonPropertyName("EMPLOYEE_INTRODUCED_ID")]
        public string? EMPLOYEE_INTRODUCED_ID { get; set; }

        [JsonPropertyName("IDENTITY_ISSUE_PLACE_EN")]
        public string? IDENTITY_ISSUE_PLACE_EN { get; set; }

        [JsonPropertyName("IDENTITY_ISSUE_PLACE_OTHER")]
        public string? IDENTITY_ISSUE_PLACE_OTHER { get; set; }

        [JsonPropertyName("PASSPORT_TYPE")]
        public string? PASSPORT_TYPE { get; set; }

        [JsonPropertyName("HI_BOOK_NO")]
        public string? HI_BOOK_NO { get; set; }

        [JsonPropertyName("PROVINCE_ID")]
        public string? PROVINCE_ID { get; set; }

        [JsonPropertyName("HOSPITAL_ID")]
        public string? HOSPITAL_ID { get; set; }

        [JsonPropertyName("HI_START_DATE")]
        public DateTime? HI_START_DATE { get; set; }

        [JsonPropertyName("HI_EXPIRE_DATE")]
        public DateTime? HI_EXPIRE_DATE { get; set; }

        [JsonPropertyName("PASS_WORK_EMAIL")]
        public string? PASS_WORK_EMAIL { get; set; }

        [JsonPropertyName("WORD_PERMIT_NO")]
        public string? WORD_PERMIT_NO { get; set; }

        [JsonPropertyName("WORD_PERMIT_ISSUE_DATE")]
        public DateTime? WORD_PERMIT_ISSUE_DATE { get; set; }

        [JsonPropertyName("WORD_PERMIT_ISSUE_PLACE")]
        public string? WORD_PERMIT_ISSUE_PLACE { get; set; }

        [JsonPropertyName("WORD_PERMIT_EXPIRE_DATE")]
        public DateTime? WORD_PERMIT_EXPIRE_DATE { get; set; }

        [JsonPropertyName("YEAR_BIRTH")]
        public int? YEAR_BIRTH { get; set; }

        [JsonPropertyName("INFO_EXTRA_STRING_4")]
        public string? INFO_EXTRA_STRING_4 { get; set; }

        [JsonPropertyName("INFO_EXTRA_STRING_5")]
        public string? INFO_EXTRA_STRING_5 { get; set; }

        [JsonPropertyName("P_ADDRESS")]
        public string? P_ADDRESS { get; set; }

        [JsonPropertyName("P_ADDRESS_EN")]
        public string? P_ADDRESS_EN { get; set; }

        [JsonPropertyName("P_COUNTRY_ID")]
        public string? P_COUNTRY_ID { get; set; }

        [JsonPropertyName("P_PROVINCE_ID")]
        public string? P_PROVINCE_ID { get; set; }

        [JsonPropertyName("P_DISTRICT_ID")]
        public string? P_DISTRICT_ID { get; set; }

        [JsonPropertyName("P_COMMUNES_ID")]
        public string? P_COMMUNES_ID { get; set; }

        [JsonPropertyName("P_HAMLET")]
        public string? P_HAMLET { get; set; }

        [JsonPropertyName("T_ADDRESS")]
        public string? T_ADDRESS { get; set; }

        [JsonPropertyName("T_ADDRESS_EN")]
        public string? T_ADDRESS_EN { get; set; }

        [JsonPropertyName("T_COUNTRY_ID")]
        public string? T_COUNTRY_ID { get; set; }

        [JsonPropertyName("T_PROVINCE_ID")]
        public string? T_PROVINCE_ID { get; set; }

        [JsonPropertyName("T_DISTRICT_ID")]
        public string? T_DISTRICT_ID { get; set; }

        [JsonPropertyName("T_COMMUNES_ID")]
        public string? T_COMMUNES_ID { get; set; }

        [JsonPropertyName("T_HAMLET")]
        public string? T_HAMLET { get; set; }

        [JsonPropertyName("PROFILE_NO")]
        public string? PROFILE_NO { get; set; }

        [JsonPropertyName("CABINET_ID")]
        public string? CABINET_ID { get; set; }

        [JsonPropertyName("PROFILE_STATUS")]
        public string? PROFILE_STATUS { get; set; }

        [JsonPropertyName("PROFILE_COMMENTS")]
        public string? PROFILE_COMMENTS { get; set; }

        [JsonPropertyName("PR_ORGANIZATION_ID_NOW")]
        public string? PR_ORGANIZATION_ID_NOW { get; set; }

        [JsonPropertyName("VISA_ISSUE_DATE")]
        public DateTime? VISA_ISSUE_DATE { get; set; }

        [JsonPropertyName("VISA_EXPIRE_DATE")]
        public DateTime? VISA_EXPIRE_DATE { get; set; }

        [JsonPropertyName("WORK_PERMIT_DATE")]
        public DateTime? WORK_PERMIT_DATE { get; set; }

        [JsonPropertyName("TEMPORARY_RESIDENCE_CAR_EXPIRE_DATE")]
        public DateTime? TEMPORARY_RESIDENCE_CAR_EXPIRE_DATE { get; set; }

        [JsonPropertyName("INFO_EXTRA_STRING_6")]
        public string? INFO_EXTRA_STRING_6 { get; set; }

        [JsonPropertyName("INFO_EXTRA_STRING_7")]
        public string? INFO_EXTRA_STRING_7 { get; set; }

        [JsonPropertyName("INFO_EXTRA_STRING_8")]
        public string? INFO_EXTRA_STRING_8 { get; set; }

        [JsonPropertyName("INFO_EXTRA_STRING_9")]
        public string? INFO_EXTRA_STRING_9 { get; set; }

        [JsonPropertyName("EMPLOYEE_INTRODUCED_AMOUNT")]
        public decimal? EMPLOYEE_INTRODUCED_AMOUNT { get; set; }

        [JsonPropertyName("EMPLOYEE_CODE")]
        public string? EMPLOYEE_CODE { get; set; }

        [JsonPropertyName("EMPLOYEE_CODE_1")]
        public string? EMPLOYEE_CODE_1 { get; set; }

        [JsonPropertyName("EMPLOYEE_CODE_2")]
        public string? EMPLOYEE_CODE_2 { get; set; }

        [JsonPropertyName("GROUP_EMPLOYEE_ID")]
        public string? GROUP_EMPLOYEE_ID { get; set; }

        [JsonPropertyName("DATE_MODIFIED")]
        public DateTime? DATE_MODIFIED { get; set; }

        [JsonPropertyName("LOCAL_NETWORK")]
        public string? LOCAL_NETWORK { get; set; }

        [JsonPropertyName("ENROLL_NUMBER")]
        public int? ENROLL_NUMBER { get; set; }

        [JsonPropertyName("END_DATE_CONTRACT")]
        public DateTime? END_DATE_CONTRACT { get; set; }

        [JsonPropertyName("CONTRACT_COMMENTS")]
        public string? CONTRACT_COMMENTS { get; set; }

        [JsonPropertyName("CONTRACT_DATE")]
        public DateTime? CONTRACT_DATE { get; set; }

        [JsonPropertyName("CONTRACT_NO")]
        public string? CONTRACT_NO { get; set; }

        [JsonPropertyName("CONTRACT_PERIOD")]
        public short? CONTRACT_PERIOD { get; set; }

        [JsonPropertyName("DUTY_RATE")]
        public decimal? DUTY_RATE { get; set; }

        [JsonPropertyName("CONTRACT_TYPE_NAME")]
        public string? CONTRACT_TYPE_NAME { get; set; }

        [JsonPropertyName("CONTRACT_TYPE_NAME_EN")]
        public string? CONTRACT_TYPE_NAME_EN { get; set; }

        [JsonPropertyName("CONTRACT_TYPE_NAME_OTHER")]
        public string? CONTRACT_TYPE_NAME_OTHER { get; set; }

        [JsonPropertyName("PR_ORGANIZATION_ID")]
        public string? PR_ORGANIZATION_ID { get; set; }

        [JsonPropertyName("POSITION_ID")]
        public string? POSITION_ID { get; set; }

        [JsonPropertyName("CAREER_ID")]
        public string? CAREER_ID { get; set; }

        [JsonPropertyName("POSITION_COMMENTS")]
        public string? POSITION_COMMENTS { get; set; }

        [JsonPropertyName("DESC_OF_WORK")]
        public string? DESC_OF_WORK { get; set; }

        [JsonPropertyName("END_DATE")]
        public DateTime? END_DATE { get; set; }

        [JsonPropertyName("LINE_MANAGER_ID")]
        public string? LINE_MANAGER_ID { get; set; }

        [JsonPropertyName("POS_DECISION_DATE")]
        public DateTime? POS_DECISION_DATE { get; set; }

        [JsonPropertyName("POS_DECISION_NO")]
        public string? POS_DECISION_NO { get; set; }

        [JsonPropertyName("EMPLOYEE_LEVEL_ID")]
        public string? EMPLOYEE_LEVEL_ID { get; set; }

        [JsonPropertyName("GROUP_POSITION_ID")]
        public string? GROUP_POSITION_ID { get; set; }

        [JsonPropertyName("POSITION_NAME")]
        public string? POSITION_NAME { get; set; }

        [JsonPropertyName("POSITION_NAME_EN")]
        public string? POSITION_NAME_EN { get; set; }

        [JsonPropertyName("POSITION_NAME_OTHER")]
        public string? POSITION_NAME_OTHER { get; set; }

        [JsonPropertyName("POSITION_INDEX_VIEW")]
        public decimal? POSITION_INDEX_VIEW { get; set; }

        [JsonPropertyName("EMPLOYEE_STATUS_NAME")]
        public string? EMPLOYEE_STATUS_NAME { get; set; }

        [JsonPropertyName("EMPLOYEE_STATUS_NAME_EN")]
        public string? EMPLOYEE_STATUS_NAME_EN { get; set; }

        [JsonPropertyName("EMPLOYEE_STATUS_NAME_OTHER")]
        public string? EMPLOYEE_STATUS_NAME_OTHER { get; set; }

        [JsonPropertyName("GROUP_POSITION_NAME")]
        public string? GROUP_POSITION_NAME { get; set; }

        [JsonPropertyName("GROUP_POSITION_NAME_EN")]
        public string? GROUP_POSITION_NAME_EN { get; set; }

        [JsonPropertyName("GROUP_POSITION_NAME_OTHER")]
        public string? GROUP_POSITION_NAME_OTHER { get; set; }

        [JsonPropertyName("EMPLOYEE_LEVEL_NAME")]
        public string? EMPLOYEE_LEVEL_NAME { get; set; }

        [JsonPropertyName("EMPLOYEE_LEVEL_NAME_EN")]
        public string? EMPLOYEE_LEVEL_NAME_EN { get; set; }

        [JsonPropertyName("EMPLOYEE_LEVEL_NAME_OTHER")]
        public string? EMPLOYEE_LEVEL_NAME_OTHER { get; set; }

        [JsonPropertyName("CAREER_NAME")]
        public string? CAREER_NAME { get; set; }

        [JsonPropertyName("CAREER_NAME_EN")]
        public string? CAREER_NAME_EN { get; set; }

        [JsonPropertyName("CAREER_NAME_OTHER")]
        public string? CAREER_NAME_OTHER { get; set; }

        [JsonPropertyName("PR_ORGANIZATION_NAME")]
        public string? PR_ORGANIZATION_NAME { get; set; }

        [JsonPropertyName("PR_ORGANIZATION_NAME_EN")]
        public string? PR_ORGANIZATION_NAME_EN { get; set; }

        [JsonPropertyName("PR_ORGANIZATION_NAME_OTHER")]
        public string? PR_ORGANIZATION_NAME_OTHER { get; set; }

        [JsonPropertyName("HR_PARENT_ORGANIZATION_ID")]
        public string? HR_PARENT_ORGANIZATION_ID { get; set; }

        [JsonPropertyName("HR_LIST_CHILD_ORGANIZATION_ID")]
        public string? HR_LIST_CHILD_ORGANIZATION_ID { get; set; }

        [JsonPropertyName("ORGANIZATION_NAME")]
        public string? ORGANIZATION_NAME { get; set; }

        [JsonPropertyName("YEARS")]
        public int? YEARS { get; set; }

        [JsonPropertyName("DOB_CURRENT_YEAR")]
        public DateTime? DOB_CURRENT_YEAR { get; set; }

        [JsonPropertyName("NUM_MONTH")]
        public int? NUM_MONTH { get; set; }

        [JsonPropertyName("NUM_YEAR")]
        public int? NUM_YEAR { get; set; }

        [JsonPropertyName("STRING_SENIORITY")]
        public string? STRING_SENIORITY { get; set; }

        [JsonPropertyName("STRING_SENIORITY_NN")]
        public string? STRING_SENIORITY_NN { get; set; }

        [JsonPropertyName("LEAVE_REASON_ID")]
        public string? LEAVE_REASON_ID { get; set; }

        [JsonPropertyName("P_ADDRESS_NEW")]
        public string? P_ADDRESS_NEW { get; set; }

        [JsonPropertyName("P_COMMUNES_ID_NEW")]
        public string? P_COMMUNES_ID_NEW { get; set; }

        [JsonPropertyName("P_PROVINCE_ID_NEW")]
        public string? P_PROVINCE_ID_NEW { get; set; }

        [JsonPropertyName("P_HAMLET_NEW")]
        public string? P_HAMLET_NEW { get; set; }

        [JsonPropertyName("T_ADDRESS_NEW")]
        public string? T_ADDRESS_NEW { get; set; }

        [JsonPropertyName("T_COMMUNES_ID_NEW")]
        public string? T_COMMUNES_ID_NEW { get; set; }

        [JsonPropertyName("T_PROVINCE_ID_NEW")]
        public string? T_PROVINCE_ID_NEW { get; set; }

        [JsonPropertyName("T_HAMLET_NEW")]
        public string? T_HAMLET_NEW { get; set; }

        [JsonPropertyName("CARD_NUMBER")]
        public string? CARD_NUMBER { get; set; }
    }


    /// <summary>
    /// Cấu trúc để load người duyệt theo Rolse và phòng ban
    /// </summary>
    public class EmployeeOrgInfo
    {
        public string EmployeeId { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
    }

    public class SetHrInfoDto
    {
        public string EMPLOYEE_ID { get; set; } = string.Empty;
        public string EMPLOYEE_NAME { get; set; } = string.Empty;
        public string PR_ORGANIZATION_ID { get; set; } = string.Empty;
        public string POSITION_ID { get; set; } = string.Empty;
        public string LINE_MANAGER_ID { get; set; } = string.Empty;
        public string WORK_EMAIL { get; set; } = string.Empty;
        public string MOBILE_PHONE { get; set; } = string.Empty;
        public string PR_ORGANIZATION_NAME { get; set; } = string.Empty;
        public string POSITION_NAME { get; set; } = string.Empty;
    }

    public class EmployeeView
    {
        public string EMPLOYEE_ID { get; set; } = string.Empty;
        public string EMPLOYEE_NAME { get; set; } = string.Empty;
        public string MOBILE_PHONE { get; set; } = string.Empty;
        public string WORK_EMAIL { get; set; } = string.Empty;
        public string? ORGANIZATION_ID { get; set; } = string.Empty;
        public string? PR_ORGANIZATION_ID_NOW { get; set; } = string.Empty;
        public string? PR_ORGANIZATION_NAME { get; set; } = string.Empty;
        public string? EMPLOYEE_CODE { get; set; } = string.Empty;
        public string? POSITION_ID { get; set; } = string.Empty;
        public string? LINE_MANAGER_ID { get; set; } = string.Empty;
    }
    public class SubEmployee
    {

        [JsonPropertyName("EMPLOYEE_ID")]
        public string? EMPLOYEE_ID { get; set; }

        [JsonPropertyName("EMPLOYEE_NAME")]
        public string? EMPLOYEE_NAME { get; set; }

        [JsonPropertyName("EMPLOYEE_STATUS_ID")]
        public string? EMPLOYEE_STATUS_ID { get; set; }

        [JsonPropertyName("EMPLOYEE_STATUS_NAME")]
        public string? EMPLOYEE_STATUS_NAME { get; set; }

        [JsonPropertyName("PR_ORGANIZATION_ID")]
        public string? PR_ORGANIZATION_ID { get; set; }

        [JsonPropertyName("PR_ORGANIZATION_ID_NOW")]
        public string? PR_ORGANIZATION_ID_NOW { get; set; }

        [JsonPropertyName("PR_ORGANIZATION_NAME")]
        public string? PR_ORGANIZATION_NAME { get; set; }

        [JsonPropertyName("POSITION_ID")]
        public string? POSITION_ID { get; set; }

        [JsonPropertyName("POSITION_NAME")]
        public string? POSITION_NAME { get; set; }
    }
}
