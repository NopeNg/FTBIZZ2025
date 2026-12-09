using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Share.Hrm.Hr
{
    // ViewModel này là kết quả JOIN nhiều bảng, đẩy ra cho Frontend
    [Table("HR_EMPLOYEE_POSITION")]
    public class Hr_Position_OrganizationModel
    {
        [Key]
        [JsonPropertyName("PR_KEY")]
        public Guid? PR_KEY { get; set; }

        [JsonPropertyName("EMPLOYEE_ID")]
        public string? EMPLOYEE_ID { get; set; }

        [JsonPropertyName("PR_ORGANIZATION_ID")]
        public string? PR_ORGANIZATION_ID { get; set; }

        [JsonPropertyName("EMPLOYEE_LEVEL_ID")]
        public string? EMPLOYEE_LEVEL_ID { get; set; }

        [JsonPropertyName("POSITION_ID")]
        public string? POSITION_ID { get; set; }

        [JsonPropertyName("LINE_MANAGER_ID")]
        public string? LINE_MANAGER_ID { get; set; }

        [JsonPropertyName("START_DATE")]
        public DateTime? START_DATE { get; set; }

        [JsonPropertyName("END_DATE")]
        public DateTime? END_DATE { get; set; }

        [JsonPropertyName("COMMENTS")]
        public string? COMMENTS { get; set; }

        [JsonPropertyName("IS_CURRENT")]
        public short? IS_CURRENT { get; set; }

        [JsonPropertyName("POS_DECISION_NO")]
        public string? POS_DECISION_NO { get; set; }

        [JsonPropertyName("POS_DECISION_DATE")]
        public DateTime? POS_DECISION_DATE { get; set; }

        [JsonPropertyName("DESC_OF_WORK")]
        public string? DESC_OF_WORK { get; set; }

        [JsonPropertyName("CAREER_ID")]
        public string? CAREER_ID { get; set; }

        [JsonPropertyName("ORGANIZATION_ID")]
        public string? ORGANIZATION_ID { get; set; }

        [JsonPropertyName("POS_DECISION_CONCURRENT_NO")]
        public string? POS_DECISION_CONCURRENT_NO { get; set; }

        [JsonPropertyName("POS_DECISION_DATE_CONCURRENT")]
        public DateTime? POS_DECISION_DATE_CONCURRENT { get; set; }

        [JsonPropertyName("POS_DECISION_DISMISS_NO")]
        public string? POS_DECISION_DISMISS_NO { get; set; }

        [JsonPropertyName("POS_DECISION_DATE_DISMISS")]
        public DateTime? POS_DECISION_DATE_DISMISS { get; set; }

        [JsonPropertyName("EXTRA_STRING_1")]
        public string? EXTRA_STRING_1 { get; set; }

        [JsonPropertyName("EXTRA_STRING_2")]
        public string? EXTRA_STRING_2 { get; set; }

        [JsonPropertyName("EXTRA_STRING_3")]
        public string? EXTRA_STRING_3 { get; set; }

        [JsonPropertyName("EXTRA_STRING_4")]
        public string? EXTRA_STRING_4 { get; set; }

        [JsonPropertyName("EXTRA_STRING_5")]
        public string? EXTRA_STRING_5 { get; set; }

        [JsonPropertyName("REASON_ID")]
        public string? REASON_ID { get; set; }

        [JsonPropertyName("MODIFIED_DATE")]
        public DateTime? MODIFIED_DATE { get; set; }

        [JsonPropertyName("LOCAL_NETWORK")]
        public string? LOCAL_NETWORK { get; set; }

        [JsonPropertyName("COMMUNES_ID")]
        public string? COMMUNES_ID { get; set; }

        [JsonPropertyName("DISTRICT_ID")]
        public string? DISTRICT_ID { get; set; }

        [JsonPropertyName("PROVINCE_ID")]
        public string? PROVINCE_ID { get; set; }

        [JsonPropertyName("JOB_DESCRIPTION")]
        public string? JOB_DESCRIPTION { get; set; }

        [JsonPropertyName("FACTORY_ID")]
        public string? FACTORY_ID { get; set; }

        [JsonPropertyName("WORKPOSITION_ID")]
        public string? WORKPOSITION_ID { get; set; }

        [JsonPropertyName("COMPANY_ID")]
        public string? COMPANY_ID { get; set; }

        [JsonPropertyName("WORKPLACE_ID")]
        public string? WORKPLACE_ID { get; set; }
        [JsonPropertyName("DT_DESCRIPTION_01")]
        public DateTime? DT_DESCRIPTION_01 { get; set; }

        [JsonPropertyName("DT_DESCRIPTION_02")]
        public DateTime? DT_DESCRIPTION_02 { get; set; }

        [JsonPropertyName("DT_DESCRIPTION_03")]
        public DateTime? DT_DESCRIPTION_03 { get; set; }

        [JsonPropertyName("TXT_DESCRIPTION_01")]
        public string? TXT_DESCRIPTION_01 { get; set; }

        [JsonPropertyName("TXT_DESCRIPTION_02")]
        public string? TXT_DESCRIPTION_02 { get; set; }

        [JsonPropertyName("TXT_DESCRIPTION_03")]
        public string? TXT_DESCRIPTION_03 { get; set; }

        [JsonPropertyName("NM_DESCRIPTION_01")]
        public decimal? NM_DESCRIPTION_01 { get; set; }

        [JsonPropertyName("NM_DESCRIPTION_02")]
        public decimal? NM_DESCRIPTION_02 { get; set; }

        [JsonPropertyName("NM_DESCRIPTION_03")]
        public decimal? NM_DESCRIPTION_03 { get; set; }

        [JsonPropertyName("IS_DIAGRAM")]
        public short? IS_DIAGRAM { get; set; }
        // Các cột bổ sung từ bảng join
        [JsonPropertyName("EMPLOYEE_LEVEL_ID_NAME")]
        public string? EMPLOYEE_LEVEL_ID_NAME { get; set; }

        [JsonPropertyName("EMPLOYEE_LEVEL_NAME_EN")]
        public string? EMPLOYEE_LEVEL_NAME_EN { get; set; }

        [JsonPropertyName("CAREER_ID_NAME")]
        public string? CAREER_ID_NAME { get; set; }

        [JsonPropertyName("EMPLOYEE_NAME")]
        public string? EMPLOYEE_NAME { get; set; }

        [JsonPropertyName("POSITION_NAME")]
        public string? POSITION_NAME { get; set; }

        [JsonPropertyName("GROUP_POSITION_ID")]
        public string? GROUP_POSITION_ID { get; set; }

        [JsonPropertyName("HR_ORGANIZATION_TYPE")]
        public string? HR_ORGANIZATION_TYPE { get; set; }

        [JsonPropertyName("PR_ORGANIZATION_NAME")]
        public string? PR_ORGANIZATION_NAME { get; set; }

        [JsonPropertyName("INFO_EXTRA_STRING_1")]
        public string? INFO_EXTRA_STRING_1 { get; set; }

        [JsonPropertyName("INFO_EXTRA_STRING_2")]
        public string? INFO_EXTRA_STRING_2 { get; set; }

        [JsonPropertyName("INFO_EXTRA_STRING_3")]
        public string? INFO_EXTRA_STRING_3 { get; set; }

        [JsonPropertyName("INFO_EXTRA_STRING_4")]
        public string? INFO_EXTRA_STRING_4 { get; set; }

        [JsonPropertyName("INFO_EXTRA_STRING_5")]
        public string? INFO_EXTRA_STRING_5 { get; set; }

        [JsonPropertyName("INFO_EXTRA_STRING_6")]
        public string? INFO_EXTRA_STRING_6 { get; set; }

        [JsonPropertyName("INFO_EXTRA_STRING_7")]
        public string? INFO_EXTRA_STRING_7 { get; set; }

        [JsonPropertyName("INFO_EXTRA_STRING_8")]
        public string? INFO_EXTRA_STRING_8 { get; set; }

        [JsonPropertyName("INFO_EXTRA_STRING_9")]
        public string? INFO_EXTRA_STRING_9 { get; set; }

        [JsonPropertyName("HR_PARENT_ORGANIZATION_ID")]
        public string? HR_PARENT_ORGANIZATION_ID { get; set; }

        [JsonPropertyName("HR_LIST_CHILD_ORGANIZATION_ID")]
        public string? HR_LIST_CHILD_ORGANIZATION_ID { get; set; }

        [JsonPropertyName("ORGANIZATION_NAME")]
        public string? ORGANIZATION_NAME { get; set; }

        [JsonPropertyName("ATTACH")]
        public string? ATTACH { get; set; }

        [JsonPropertyName("VIEW_SALARY")]
        public string? VIEW_SALARY { get; set; }

        [JsonPropertyName("LINE_MANAGER_NAME")]
        public string? LINE_MANAGER_NAME { get; set; }

        [JsonPropertyName("PROVINCE_NAME")]
        public string? PROVINCE_NAME { get; set; }

        [JsonPropertyName("DISTRICT_NAME")]
        public string? DISTRICT_NAME { get; set; }

        [JsonPropertyName("COMMUNES_NAME")]
        public string? COMMUNES_NAME { get; set; }

        [JsonPropertyName("JOB_DESCRIPTION_DM")]
        public string? JOB_DESCRIPTION_DM { get; set; }

        [JsonPropertyName("PR_ORGANIZATION_NAME_OTHER")]
        public string? PR_ORGANIZATION_NAME_OTHER { get; set; }

        [JsonPropertyName("PR_ORGANIZATION_NAME_EN")]
        public string? PR_ORGANIZATION_NAME_EN { get; set; }

        [JsonPropertyName("POSITION_NAME_OTHER")]
        public string? POSITION_NAME_OTHER { get; set; }

        [JsonPropertyName("POSITION_NAME_EN")]
        public string? POSITION_NAME_EN { get; set; }

        [JsonPropertyName("EMPLOYEE_LEVEL_NAME")]
        public string? EMPLOYEE_LEVEL_NAME { get; set; }

        [JsonPropertyName("LINE_MANAGER_CODE")]
        public string? LINE_MANAGER_CODE { get; set; }

        [JsonPropertyName("EFFECTIVE_DATE")]
        public DateTime? EFFECTIVE_DATE { get; set; }
    }
}
