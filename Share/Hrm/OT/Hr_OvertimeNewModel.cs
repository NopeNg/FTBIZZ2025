using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Hrm.OT
{
    public class Hr_OvertimeNewModel
    {
        [JsonPropertyName("PR_KEY")] public Guid PR_KEY { get; set; }
        [JsonPropertyName("EMPLOYEE_ID")] public string EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("TIME_IN")] public DateTime TIME_IN { get; set; }
        [JsonPropertyName("TIME_OUT")] public DateTime TIME_OUT { get; set; }
        [JsonPropertyName("PR_KEY_CANCEL")] public Guid PR_KEY_CANCEL { get; set; }
        [JsonPropertyName("SHIFT_ID")] public string SHIFT_ID { get; set; } = string.Empty;
        [JsonPropertyName("START_DATE")] public DateTime START_DATE { get; set; }
        [JsonPropertyName("END_DATE")] public DateTime END_DATE { get; set; }
        [JsonPropertyName("OVER_TIME_REG")] public decimal OVER_TIME_REG { get; set; } = 0m;
        [JsonPropertyName("RATE_OT")] public decimal RATE_OT { get; set; } = 0m;
        [JsonPropertyName("COMMENT")] public string COMMENT { get; set; } = string.Empty;
        [JsonPropertyName("COLUMN_TYPE_ID")] public string COLUMN_TYPE_ID { get; set; } = string.Empty;
        [JsonPropertyName("IS_DG")] public short IS_DG { get; set; }
        [JsonPropertyName("IS_CG")] public short IS_CG { get; set; }
        [JsonPropertyName("IS_CN")] public short IS_CN { get; set; }
        [JsonPropertyName("REASON")] public string REASON { get; set; } = string.Empty;
        [JsonPropertyName("MSG_WARNING_AUTO")] public string MSG_WARNING_AUTO { get; set; } = string.Empty;
        [JsonPropertyName("MSG_WARNING_MANUAL")] public string MSG_WARNING_MANUAL { get; set; } = string.Empty;
        [JsonPropertyName("OT_BREAK")] public int OT_BREAK { get; set; }
        [JsonPropertyName("IS_INCURRED")] public bool IS_INCURRED { get; set; }
        [JsonPropertyName("OVERTIME_REASON_ID")] public string OVERTIME_REASON_ID { get; set; } = string.Empty;
        [JsonPropertyName("EX_NUM_A1")] public decimal EX_NUM_A1 { get; set; }
        [JsonPropertyName("EX_NUM_A2")] public decimal EX_NUM_A2 { get; set; }
        [JsonPropertyName("EX_NUM_A3")] public decimal EX_NUM_A3 { get; set; }
        [JsonPropertyName("EX_NUM_A4")] public decimal EX_NUM_A4 { get; set; }
        [JsonPropertyName("EX_NUM_A5")] public decimal EX_NUM_A5 { get; set; }
        [JsonPropertyName("EX_TX_A1")] public string EX_TX_A1 { get; set; } = string.Empty;
        [JsonPropertyName("EX_TX_A2")] public string EX_TX_A2 { get; set; } = string.Empty;
        [JsonPropertyName("EX_TX_A3")] public string EX_TX_A3 { get; set; } = string.Empty;
        [JsonPropertyName("EX_TX_A4")] public string EX_TX_A4 { get; set; } = string.Empty;
        [JsonPropertyName("EX_TX_A5")] public string EX_TX_A5 { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_ID_RIS")] public string EMPLOYEE_ID_RIS { get; set; } = string.Empty;
        [JsonPropertyName("USER_ID")] public string USER_ID { get; set; } = string.Empty;
        [JsonPropertyName("USER_ID_MODIFIED")] public string USER_ID_MODIFIED { get; set; } = string.Empty;
        [JsonPropertyName("LOCAL_NETWORK")] public string LOCAL_NETWORK { get; set; } = string.Empty;
        [JsonPropertyName("DATE_CREATE")] public DateTime DATE_CREATE { get; set; }
        [JsonPropertyName("MODIFIED_DATE")] public DateTime MODIFIED_DATE { get; set; }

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
        [JsonPropertyName("NEXT_EMPLOYEE")] public string? NEXT_EMPLOYEE { get; set; }

        
    }
}
