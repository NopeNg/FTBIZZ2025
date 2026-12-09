using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Share.Hrm.Hr
{
    [Table("HR_EMPLOYEE_CONTRACT")]
    public class Hr_Employee_Contract_ViewModel
    {
        // Các cột từ HR_EMPLOYEE_CONTRACT (entity)
        [Key]
        [JsonPropertyName("PR_KEY")]
        public Guid PR_KEY { get; set; }

        [JsonPropertyName("EMPLOYEE_ID")]
        public string? EMPLOYEE_ID { get; set; }

        [JsonPropertyName("CONTRACT_TYPE_ID")]
        public string? CONTRACT_TYPE_ID { get; set; }

        [JsonPropertyName("START_DATE")]
        public DateTime? START_DATE { get; set; }

        [JsonPropertyName("END_DATE")]
        public DateTime? END_DATE { get; set; }


        [JsonPropertyName("COMMENTS")]
        public string? COMMENTS { get; set; }

        [JsonPropertyName("CONTRACT_NO")]
        public string? CONTRACT_NO { get; set; }

        [JsonPropertyName("CONTRACT_DATE")]
        public DateTime? CONTRACT_DATE { get; set; }

        [JsonPropertyName("CONTRACT_PERIOD")]
        public short? CONTRACT_PERIOD { get; set; }

        [JsonPropertyName("DUTY_RATE")]
        public decimal? DUTY_RATE { get; set; }

        [JsonPropertyName("ORGANIZATION_ID")]
        public string? ORGANIZATION_ID { get; set; }

        [JsonPropertyName("EXTRA_STRING_1")]
        public string? EXTRA_STRING_1 { get; set; }

        [JsonPropertyName("EXTRA_STRING_2")]
        public string? EXTRA_STRING_2 { get; set; }

        [JsonPropertyName("EXTRA_STRING_3")]
        public string? EXTRA_STRING_3 { get; set; }

        [JsonPropertyName("REVIEW_RESULT")]
        public string? REVIEW_RESULT { get; set; }

        [JsonPropertyName("IS_SALARY_NET")]
        public short? IS_SALARY_NET { get; set; }

        [JsonPropertyName("STATUS_APPROVE")]
        public string? STATUS_APPROVE { get; set; }

        [JsonPropertyName("POINT_EVALUATION")]
        public decimal? POINT_EVALUATION { get; set; }

        [JsonPropertyName("MODIFIED_DATE")]
        public DateTime? MODIFIED_DATE { get; set; }

        [JsonPropertyName("LOCAL_NETWORK")]
        public string? LOCAL_NETWORK { get; set; }

        [JsonPropertyName("CONTRACT_PROGRESS_ID")]
        public string? CONTRACT_PROGRESS_ID { get; set; }

        [JsonPropertyName("EXTRA_STRING_4")]
        public string? EXTRA_STRING_4 { get; set; }

        [JsonPropertyName("EXTRA_STRING_5")]
        public string? EXTRA_STRING_5 { get; set; }

        [JsonPropertyName("EXTRA_STRING_6")]
        public string? EXTRA_STRING_6 { get; set; }

        // Các cột bổ sung từ bảng join
        [JsonPropertyName("EMPLOYEE_NAME")]
        public string? EMPLOYEE_NAME { get; set; }

        [JsonPropertyName("CONTRACT_TYPE_NAME")]
        public string? CONTRACT_TYPE_NAME { get; set; }

        [JsonPropertyName("ORGANIZATION_NAME")]
        public string? ORGANIZATION_NAME { get; set; }

        [JsonPropertyName("CONTRACT_PROGRESS_NAME")]
        public string? CONTRACT_PROGRESS_NAME { get; set; }

        // Nếu thêm join mới
        [JsonPropertyName("BANK_NAME")]
        public string? BANK_NAME { get; set; }

        //HR_EMPLOYEE_ECONTRACT
        [JsonPropertyName("ECONTRACT_NO")]
        public string? ECONTRACT_NO { get; set; }

        [JsonPropertyName("PR_KEY_ECONTRACT")]
        public string? PR_KEY_ECONTRACT { get; set; }

        [JsonPropertyName("EMPLOYEE_SIGN")]
        public string? EMPLOYEE_SIGN { get; set; }

        [JsonPropertyName("EMPLOYEE_SIGN_DATE")]
        public DateTime? EMPLOYEE_SIGN_DATE { get; set; }

        [JsonPropertyName("EMPLOYEE_SIGN_STATUS_ID")]
        public string? EMPLOYEE_SIGN_STATUS_ID { get; set; }

        [JsonPropertyName("MANAGER_ID")]
        public string? MANAGER_ID { get; set; }

        [JsonPropertyName("MANAGER_SIGN")]
        public string? MANAGER_SIGN { get; set; }

        [JsonPropertyName("MANAGER_SIGN_DATE")]
        public DateTime? MANAGER_SIGN_DATE { get; set; }

        [JsonPropertyName("MANAGER_SIGN_STATUS_ID")]
        public string? MANAGER_SIGN_STATUS_ID { get; set; }

        [JsonPropertyName("SELECTED")]
        public int SELECTED { get; set; }

        [JsonPropertyName("ECONTRACT")]
        public string? ECONTRACT { get; set; }

        [JsonPropertyName("ATTACH")]
        public string? ATTACH { get; set; }

        [JsonPropertyName("ATTACH1")]
        public string? ATTACH1 { get; set; }

        [JsonPropertyName("ATTACH2")]
        public string? ATTACH2 { get; set; }

        [JsonPropertyName("VIEW_SALARY")]
        public string? VIEW_SALARY { get; set; }

        [JsonPropertyName("EMPLOYEE_NAME_OTHER")]
        public string? EMPLOYEE_NAME_OTHER { get; set; }

        [JsonPropertyName("IS_ECONTRACT")]
        public int IS_ECONTRACT { get; set; }

        [JsonPropertyName("IS_APPENDIX")]
        public int IS_APPENDIX { get; set; }
    }
}
