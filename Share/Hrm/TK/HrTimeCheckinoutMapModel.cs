using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Hrm.TK
{
    public class HrTimeCheckinoutMapModel
    {
        [Key][JsonPropertyName("PR_KEY")][JsonRequired] public Guid PR_KEY { get; set; }
        [JsonPropertyName("EMPLOYEE_ID")][JsonRequired] public string EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("TIME_CHECK")][JsonRequired] public DateTime TIME_CHECK { get; set; } = DateTime.Now;
        [JsonPropertyName("DATE_CHECK")][JsonRequired] public DateTime DATE_CHECK { get; set; } = DateTime.Today;
        [JsonPropertyName("CHECK_TYPE")][JsonRequired] public string CHECK_TYPE { get; set; } = string.Empty;
        [JsonPropertyName("MAP_X")][JsonRequired] public string MAP_X { get; set; } = string.Empty;
        [JsonPropertyName("MAP_Y")][JsonRequired] public string MAP_Y { get; set; } = string.Empty;
        [JsonPropertyName("MAP_Z")][JsonRequired] public string MAP_Z { get; set; } = string.Empty;
        [JsonPropertyName("ADRRESS_MAP")][JsonRequired] public string ADRRESS_MAP { get; set; } = string.Empty;
        [JsonPropertyName("CHECK_STATUS")][JsonRequired] public string CHECK_STATUS { get; set; } = string.Empty;
        [JsonPropertyName("CHECK_COMMENT")][JsonRequired] public string CHECK_COMMENT { get; set; } = string.Empty;
        [JsonPropertyName("TIM_CHECK_FULL")][JsonRequired] public DateTime TIM_CHECK_FULL { get; set; }
        [JsonPropertyName("ADJ_MINUTE")][JsonRequired] public decimal ADJ_MINUTE { get; set; }
        [JsonPropertyName("IS_ONLINE")][JsonRequired] public bool IS_ONLINE { get; set; }
        [JsonPropertyName("EXTRA_STRING_1")][JsonRequired] public string EXTRA_STRING_1 { get; set; } = string.Empty;
        [JsonPropertyName("IMAGES")] public byte[]? IMAGES { get; set; }
        [JsonPropertyName("DATE_CREATE")] public DateTime DATE_CREATE { get; set; }
        [JsonPropertyName("DATE_MODIFILE")] public DateTime DATE_MODIFILE { get; set; }
        [JsonPropertyName("REASON_ERR_TIMESHEET")][JsonRequired] public string REASON_ERR_TIMESHEET { get; set; } = string.Empty;

        /*-------- Các cột cần dùng cho quy trình duyệt ---------*/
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
        [JsonPropertyName("APPROVED_EMPLOYEE_ID")] public string APPROVED_EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("YEAR_PERIOD")] public int YEAR_PERIOD { get; set; }
        [JsonPropertyName("MONTH_PERIOD")] public int MONTH_PERIOD { get; set; }

        /* Các cột join */
        [JsonPropertyName("EMPLOYEE_NAME")] public string EMPLOYEE_NAME { get; set; } = string.Empty;
        [JsonPropertyName("PR_ORGANIZATION_NAME")] public string PR_ORGANIZATION_NAME { get; set; } = string.Empty;
        [JsonPropertyName("POSITION_NAME")] public string POSITION_NAME { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_ID_CHECK_NAME")] public string EMPLOYEE_ID_CHECK_NAME { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_ID_APPROVED_NAME")] public string EMPLOYEE_ID_APPROVED_NAME { get; set; } = string.Empty;
        [JsonPropertyName("NEXT_EMPLOYEE_NAME")] public string NEXT_EMPLOYEE_NAME { get; set; } = string.Empty;
        [JsonPropertyName("IS_ATTACH")] public bool IS_ATTACH { get; set; }
        [JsonPropertyName("LIST_VIEW")] public string LIST_VIEW { get; set; } = string.Empty;
        [JsonPropertyName("LIST_STEP")] public string LIST_STEP { get; set; } = string.Empty;
        /* Bước duyệt hiện tại của người đăng nhập - TryApprovalStep/TryCancelStep đọc cột này để xác định quyền */
        [JsonPropertyName("STEP_NOW")] public string STEP_NOW { get; set; } = string.Empty;
        [JsonPropertyName("STEP_EMPLOYEE_NAME")] public string STEP_EMPLOYEE_NAME { get; set; } = string.Empty;
        [JsonPropertyName("JOB_TRAN_STATUS_NAME")] public string JOB_TRAN_STATUS_NAME { get; set; } = string.Empty;

    }

}
