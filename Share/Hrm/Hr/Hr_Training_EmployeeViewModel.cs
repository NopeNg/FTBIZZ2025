using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Share.Hrm.Hr
{
    public class Hr_Training_EmployeeViewModel
    {
        public string? EMPLOYEE_ID { get; set; }
        public string? TRAN_NO_TRAINING_COURSE { get; set; }
        public DateTime? START_DATE_RED { get; set; }
        public string? STATUS_TRAINING { get; set; }
        public string? CONTENT_TRAINING_ID { get; set; }

    }
    // View model hiển thị Thông tin khóa đào tạo nội bộ
    [Table("HR_TRAINING_EMPLOYEE")]
    public class Hr_Training_EmployeeView
    {
        // Các cột từ HR_TRAINING_EMPLOYEE (entity)
        [Key]
        [JsonPropertyName("PR_KEY")]
        public string? PR_KEY { get; set; }

        [JsonPropertyName("TRAIN_NO_TRAINING_COURSE")]
        public string? TRAIN_NO_TRAINING_COURSE { get; set; }

        [JsonPropertyName("EMPLOYEE_ID")]
        public string? EMPLOYEE_ID { get; set; }

        [JsonPropertyName("START_DATE_RED")]
        public DateTime? START_DATE_RED { get; set; }

        [JsonPropertyName("STATUS_TRAINING")]
        public string? STATUS_TRAINING { get; set; }

        [JsonPropertyName("IS_COMMIT")]
        public short? IS_COMMIT { get; set; }

        [JsonPropertyName("LEVEL_TRAINING_ID")]
        public string? LEVEL_TRAINING_ID { get; set; }

        [JsonPropertyName("IS_PASS")]
        public short? IS_PASS { get; set; }

        [JsonPropertyName("ACTUAL_COST_A_EM_PAY")]
        public decimal? ACTUAL_COST_A_EM_PAY { get; set; }

        [JsonPropertyName("ACTUAL_COST_A_EM_PAID")]
        public decimal? ACTUAL_COST_A_EM_PAID { get; set; }

        [JsonPropertyName("COMMENTS")]
        public string? COMMENTS { get; set; }

        [JsonPropertyName("USER_ID")]
        public string? USER_ID { get; set; }

        [JsonPropertyName("CONTENT_TRAINING_ID")]
        public string? CONTENT_TRAINING_ID { get; set; }

        [JsonPropertyName("POINT")]
        public decimal? POINT { get; set; }

        [JsonPropertyName("IS_JOIN")]
        public short? IS_JOIN { get; set; }

        [JsonPropertyName("COMMIT_NO")]
        public string? COMMIT_NO { get; set; }

        [JsonPropertyName("SOURCE_TYPE")]
        public string? SOURCE_TYPE { get; set; }

        [JsonPropertyName("IS_CERTIFICATION")]
        public short? IS_CERTIFICATION { get; set; }

        [JsonPropertyName("TRA_EMP_EX1")]
        public string? TRA_EMP_EX1 { get; set; }

        [JsonPropertyName("TRA_EMP_EX2")]
        public string? TRA_EMP_EX2 { get; set; }

        [JsonPropertyName("TRA_EMP_EX3")]
        public string? TRA_EMP_EX3 { get; set; }

        [JsonPropertyName("TRA_EMP_EX4")]
        public string? TRA_EMP_EX4 { get; set; }

        [JsonPropertyName("TRA_EMP_EX5")]
        public string? TRA_EMP_EX5 { get; set; }

        [JsonPropertyName("TRA_EMP_EX6")]
        public string? TRA_EMP_EX6 { get; set; }

        [JsonPropertyName("TRA_EMP_DATE_EX")]
        public DateTime? TRA_EMP_DATE_EX { get; set; }

        [JsonPropertyName("COMMIT_DATE")]
        public DateTime? COMMIT_DATE { get; set; }

        [JsonPropertyName("COMMIT_EXP")]
        public DateTime? COMMIT_EXP { get; set; }

        [JsonPropertyName("IS_EMPLOYEE_JOIN")]
        public bool? IS_EMPLOYEE_JOIN { get; set; }

        [JsonPropertyName("MEMBER_CODE")]
        public string? MEMBER_CODE { get; set; }

        [JsonPropertyName("IS_SEND")]
        public bool? IS_SEND { get; set; }

        [JsonPropertyName("EMP_STAGE_ID")]
        public string? EMP_STAGE_ID { get; set; }

        [JsonPropertyName("OBTAIN_STAGE_DATE")]
        public DateTime? OBTAIN_STAGE_DATE { get; set; }

        [JsonPropertyName("EXPIRE_STAGE_DATE")]
        public DateTime? EXPIRE_STAGE_DATE { get; set; }
    }
}
