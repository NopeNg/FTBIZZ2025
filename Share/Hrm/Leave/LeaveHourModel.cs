using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Hrm.Leave
{
    public class LeaveHourModel
    {
        [JsonPropertyName("PR_KEY")] public Guid PR_KEY { get; set; }
        [JsonPropertyName("EMPLOYEE_ID")] public string EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("LEAVE_REASON_ID")] public string LEAVE_REASON_ID { get; set; } = string.Empty;
        [JsonPropertyName("COMMENTS")] public string COMMENTS { get; set; } = string.Empty;
        [JsonPropertyName("RQ_DAY_START")] public DateTime RQ_DAY_START { get; set; }
        [JsonPropertyName("RQ_END_START")] public DateTime RQ_END_START { get; set; }
        [JsonPropertyName("RQ_NUM_DAY")] public decimal RQ_NUM_DAY { get; set; }
        [JsonPropertyName("ACP_DATE")] public DateTime ACP_DATE { get; set; }
        [JsonPropertyName("ACP_DAY_START")] public DateTime? ACP_DAY_START { get; set; }
        [JsonPropertyName("ACP_DAY_END")] public DateTime? ACP_DAY_END { get; set; }
        [JsonPropertyName("ACP_NUM_DAY")] public decimal ACP_NUM_DAY { get; set; }
        [JsonPropertyName("LEAVE_HOUR")] public decimal LEAVE_HOUR { get; set; }
        [JsonPropertyName("SUB_EMPLOYEE_ID")] public string SUB_EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("EXCLUDE_WORKDAY_ID")] public string EXCLUDE_WORKDAY_ID { get; set; } = string.Empty;
        [JsonPropertyName("IS_HOLIDAY")] public short IS_HOLIDAY { get; set; }
        [JsonPropertyName("EMPLOYEE_ID_CHECK_OTHER")] public string EMPLOYEE_ID_CHECK_OTHER { get; set; } = string.Empty;
        [JsonPropertyName("PROJECT_ID")] public string PROJECT_ID { get; set; } = string.Empty;
        [JsonPropertyName("USER_ID")] public string USER_ID { get; set; } = string.Empty;
        [JsonPropertyName("DATE_CREATED")] public DateTime DATE_CREATED { get; set; }
        [JsonPropertyName("DATE_MODIFILE")] public DateTime DATE_MODIFILE { get; set; }

        /*-------- Các cột cần dùng cho quy trình duyệt ---------*/
        [JsonPropertyName("TYPE_PLAN")] public string TYPE_PLAN { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_ID_REG")] public string EMPLOYEE_ID_REG { get; set; } = string.Empty;
        [JsonPropertyName("PR_ORGANIZATION_ID")] public string PR_ORGANIZATION_ID { get; set; } = string.Empty;
        [JsonPropertyName("POSITION_ID")] public string POSITION_ID { get; set; } = string.Empty;
        [JsonPropertyName("JOB_TRAN_ID")] public string JOB_TRAN_ID { get; set; } = string.Empty;
        [JsonPropertyName("JOB_TRAN_STATUS_ID")] public string JOB_TRAN_STATUS_ID { get; set; } = string.Empty;
        [JsonPropertyName("FR_KEY_STEP")] public Guid FR_KEY_STEP { get; set; }
        [JsonPropertyName("STEP_ID")] public int STEP_ID { get; set; }
        [JsonPropertyName("EMAIL_STEP_ID")] public int EMAIL_STEP_ID { get; set; }
        [JsonPropertyName("STEP_EMPLOYEE_ID")] public string STEP_EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("NEXT_EMPLOYEE_ID")] public string NEXT_EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_ID_CHECK")] public string EMPLOYEE_ID_CHECK { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_ID_APPROVED")] public string EMPLOYEE_ID_APPROVED { get; set; } = string.Empty;
    }
}
