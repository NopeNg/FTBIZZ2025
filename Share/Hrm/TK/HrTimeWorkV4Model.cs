using System;
using System.Text.Json.Serialization;

namespace Share.Hrm.TK
{
    public class HrTimeWorkV4Model
    {
        [JsonPropertyName("PR_KEY")] public Guid PR_KEY { get; set; }
        [JsonPropertyName("DATE_WORK")] public DateTime DATE_WORK { get; set; }
        [JsonPropertyName("EMPLOYEE_ID")] public string EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("TIME_WORK_TYPE_ID")] public string TIME_WORK_TYPE_ID { get; set; } = string.Empty;
        [JsonPropertyName("USER_ENROLL_NUMBER")] public int USER_ENROLL_NUMBER { get; set; }
        [JsonPropertyName("ORGANIZATION_ID")] public string ORGANIZATION_ID { get; set; } = string.Empty;
        [JsonPropertyName("PR_ORGANIZATION_ID")] public string PR_ORGANIZATION_ID { get; set; } = string.Empty;
        [JsonPropertyName("HR_PARENT_ORGANIZATION_ID")] public string HR_PARENT_ORGANIZATION_ID { get; set; } = string.Empty;
        [JsonPropertyName("POSITION_ID")] public string POSITION_ID { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_LEVEL_ID")] public string EMPLOYEE_LEVEL_ID { get; set; } = string.Empty;
        [JsonPropertyName("CONTRACT_TYPE_ID")] public string CONTRACT_TYPE_ID { get; set; } = string.Empty;
        [JsonPropertyName("SHIFT_ID")] public string SHIFT_ID { get; set; } = string.Empty;
        [JsonPropertyName("WORKDAY_TYPE")] public string WORKDAY_TYPE { get; set; } = string.Empty;

        [JsonPropertyName("DATETIME_IN_1")] public DateTime? DATETIME_IN_1 { get; set; }
        [JsonPropertyName("DATETIME_OUT_1")] public DateTime? DATETIME_OUT_1 { get; set; }
        [JsonPropertyName("DATETIME_IN_2")] public DateTime? DATETIME_IN_2 { get; set; }
        [JsonPropertyName("DATETIME_OUT_2")] public DateTime? DATETIME_OUT_2 { get; set; }

        [JsonPropertyName("LEAVE_REASON_ID")] public string LEAVE_REASON_ID { get; set; } = string.Empty;
        [JsonPropertyName("LEAVE_REASON_ID_1")] public string LEAVE_REASON_ID_1 { get; set; } = string.Empty;
        [JsonPropertyName("LEAVE_REASON_ID_2")] public string LEAVE_REASON_ID_2 { get; set; } = string.Empty;
        [JsonPropertyName("LEAVE_REASON_COLOR1")] public string LEAVE_REASON_COLOR1 { get; set; } = string.Empty;
        [JsonPropertyName("LEAVE_REASON_COLOR2")] public string LEAVE_REASON_COLOR2 { get; set; } = string.Empty;
        [JsonPropertyName("LEAVE_REASON_OTHER")] public string LEAVE_REASON_OTHER { get; set; } = string.Empty;

        [JsonPropertyName("COUNT_TIMECHECK")] public int COUNT_TIMECHECK { get; set; }
        [JsonPropertyName("COUNT_TIMECHECK_MANUAL")] public int COUNT_TIMECHECK_MANUAL { get; set; }
        [JsonPropertyName("COUNT_TIMECHECK_DAY")] public int COUNT_TIMECHECK_DAY { get; set; }

        [JsonPropertyName("WORK_DAY")] public decimal WORK_DAY { get; set; }
        [JsonPropertyName("WORK_HOUR")] public decimal WORK_HOUR { get; set; }
        [JsonPropertyName("LATE_TIME_IN")] public decimal LATE_TIME_IN { get; set; }
        [JsonPropertyName("EARLY_TIME_OUT")] public decimal EARLY_TIME_OUT { get; set; }
        [JsonPropertyName("IS_LATE_IN")] public short IS_LATE_IN { get; set; }
        [JsonPropertyName("IS_EARLY_OUT")] public short IS_EARLY_OUT { get; set; }
        [JsonPropertyName("EX_OVER_TIME")] public decimal EX_OVER_TIME { get; set; }
        [JsonPropertyName("WORK_TIME")] public decimal WORK_TIME { get; set; }
        [JsonPropertyName("DAYS_REG")] public decimal DAYS_REG { get; set; }

        // Các cột thông tin nhân viên join kèm theo trong SP Usp_LoadDataMonthHrTimeWorkV4_Page
        [JsonPropertyName("EMPLOYEE_NAME")] public string EMPLOYEE_NAME { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_CODE")] public string EMPLOYEE_CODE { get; set; } = string.Empty;
        [JsonPropertyName("POSITION_NAME")] public string POSITION_NAME { get; set; } = string.Empty;
        [JsonPropertyName("PR_ORGANIZATION_NAME")] public string PR_ORGANIZATION_NAME { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_LEVEL_NAME")] public string EMPLOYEE_LEVEL_NAME { get; set; } = string.Empty;
        [JsonPropertyName("WEEK_NAME")] public string WEEK_NAME { get; set; } = string.Empty;
        [JsonPropertyName("SHIFT_ID_T")] public string SHIFT_ID_T { get; set; } = string.Empty;

        // Phân trang
        [JsonPropertyName("TOTAL_ROWS")] public int TOTAL_ROWS { get; set; }
    }
}
