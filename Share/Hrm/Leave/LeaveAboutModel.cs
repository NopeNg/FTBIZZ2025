using Main.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Share.Hrm.Leave
{
    [Table("HR_EMPLOYEE_LEAVE_ABOUT")]
    public class LeaveAboutModel
    {
        [Key][JsonPropertyName("PR_KEY")] public Guid PR_KEY { get; set; }
        //[JsonPropertyName("STT")] public int STT { get; set; }
        [JsonPropertyName("FR_KEY_UNEXPECTED_LEAVE")] public Guid FR_KEY_UNEXPECTED_LEAVE { get; set; } = Guid.Empty;
        [JsonPropertyName("LEAVE_NO")] public string LEAVE_NO { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_ID")] public string EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("LEAVE_REASON_ID")] public string LEAVE_REASON_ID { get; set; } = string.Empty;
        [JsonPropertyName("COMMENTS")] public string COMMENTS { get; set; } = string.Empty;
        [JsonPropertyName("RQ_DAY_START")] public DateTime RQ_DAY_START { get; set; } = DateTime.Today;
        [JsonPropertyName("RQ_END_START")] public DateTime RQ_END_START { get; set; } = DateTime.Today;
        [JsonPropertyName("RQ_NUM_DAY")] public decimal RQ_NUM_DAY { get; set; }
        [JsonPropertyName("ACP_DATE")] public DateTime ACP_DATE { get; set; }
        [JsonPropertyName("ACP_EMPLOYEE_ID")] public string ACP_EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("ACP_DAY_START")] public DateTime ACP_DAY_START { get; set; } = DateTime.Today;
        [JsonPropertyName("ACP_DAY_END")] public DateTime ACP_DAY_END { get; set; } = DateTime.Today;
        [JsonPropertyName("ACP_NUM_DAY")] public decimal ACP_NUM_DAY { get; set; }
        [JsonPropertyName("STATUS")] public string STATUS { get; set; } = string.Empty;
        [JsonPropertyName("DATE_CREATE")] public DateTime DATE_CREATE { get; set; } = DateTime.Now;
        [JsonPropertyName("DATE_ADD_NEW")] public DateTime DATE_ADD_NEW { get; set; } = DateTime.Now;
        [JsonPropertyName("DATE_MODIFILE")] public DateTime DATE_MODIFILE { get; set; } = DateTime.Now;
        [JsonPropertyName("USER_ID")] public string USER_ID { get; set; } = string.Empty;
        [JsonPropertyName("LOT1")] public short LOT1 { get; set; }
        [JsonPropertyName("LOT2")] public short LOT2 { get; set; }
        [JsonPropertyName("IS_HOLIDAY")] public short IS_HOLIDAY { get; set; }
        [JsonPropertyName("IS_SEND_EMAIL")] public short IS_SEND_EMAIL { get; set; }
        [JsonPropertyName("EMAIL_TO")] public string EMAIL_TO { get; set; } = string.Empty;
        [JsonPropertyName("EMAIL_CC")] public string EMAIL_CC { get; set; } = string.Empty;
        [JsonPropertyName("EMAIL_BCC")] public string EMAIL_BCC { get; set; } = string.Empty;
        [JsonPropertyName("SUB_EMPLOYEE_ID")] public string SUB_EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("LEAVE_HOUR")] public decimal LEAVE_HOUR { get; set; }
        [JsonPropertyName("LEAVE_EXTRA_1")] public string LEAVE_EXTRA_1 { get; set; } = string.Empty;
        [JsonPropertyName("LEAVE_EXTRA_2")] public string LEAVE_EXTRA_2 { get; set; } = string.Empty;
        [JsonPropertyName("LEAVE_EXTRA_3")] public string LEAVE_EXTRA_3 { get; set; } = string.Empty;
        [JsonPropertyName("LEAVE_EXTRA_4")] public string LEAVE_EXTRA_4 { get; set; } = string.Empty;
        [JsonPropertyName("VEHICLE_ID")] public string VEHICLE_ID { get; set; } = string.Empty;
        [JsonPropertyName("USER_MODIFILE_ID")] public string USER_MODIFILE_ID { get; set; } = string.Empty;
        [JsonPropertyName("LEAVE_DATE_1")] public DateTime? LEAVE_DATE_1 { get; set; }
        [JsonPropertyName("LEAVE_DATE_2")] public DateTime? LEAVE_DATE_2 { get; set; }
        [JsonPropertyName("LEAVE_DATE_3")] public DateTime? LEAVE_DATE_3 { get; set; }
        [JsonPropertyName("LEAVE_NUM_1")] public decimal LEAVE_NUM_1 { get; set; }
        [JsonPropertyName("LEAVE_NUM_2")] public decimal LEAVE_NUM_2 { get; set; }
        [JsonPropertyName("LEAVE_NUM_3")] public decimal LEAVE_NUM_3 { get; set; }
        [JsonPropertyName("EXCLUDE_WORKDAY_ID")] public string EXCLUDE_WORKDAY_ID { get; set; } = string.Empty;
        [JsonPropertyName("MSG_WARNING_AUTO")] public string MSG_WARNING_AUTO { get; set; } = string.Empty;
        [JsonPropertyName("MSG_WARNING_MANUAL")] public string MSG_WARNING_MANUAL { get; set; } = string.Empty;
        [JsonPropertyName("PR_KEY_CANCEL")] public Guid PR_KEY_CANCEL { get; set; }
        [JsonPropertyName("LEAVE_REASON_TYPE_ID")] public string LEAVE_REASON_TYPE_ID { get; set; } = string.Empty;
        [JsonPropertyName("SUB_LEAVE_REASON_ID")] public string SUB_LEAVE_REASON_ID { get; set; } = string.Empty;

        /* --------- Cột liên quan quy trình duyệt --------- */
        [JsonPropertyName("YEAR_PERIOD")] public int YEAR_PERIOD { get; set; }
        [JsonPropertyName("MONTH_PERIOD")] public int MONTH_PERIOD { get; set; }
        [JsonPropertyName("PR_ORGANIZATION_ID")] public string PR_ORGANIZATION_ID { get; set; } = string.Empty;
        [JsonPropertyName("POSITION_ID")] public string POSITION_ID { get; set; } = string.Empty;
        [JsonPropertyName("FR_KEY_STEP")] public Guid FR_KEY_STEP { get; set; }
        [JsonPropertyName("JOB_TRAN_ID")] public string JOB_TRAN_ID { get; set; } = string.Empty;
        [JsonPropertyName("JOB_TRAN_STATUS_ID")] public string JOB_TRAN_STATUS_ID { get; set; } = string.Empty;
        [JsonPropertyName("LEAVE_TYPE")] public string LEAVE_TYPE { get; set; } = string.Empty;
        [JsonPropertyName("STEP_ID")] public int STEP_ID { get; set; }
        [JsonPropertyName("EMAIL_STEP_ID")] public int EMAIL_STEP_ID { get; set; }
        [JsonPropertyName("EMPLOYEE_ID_REG")] public string EMPLOYEE_ID_REG { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_ID_CHECK")] public string EMPLOYEE_ID_CHECK { get; set; } = string.Empty;
        [JsonPropertyName("STEP_EMPLOYEE_ID")] public string STEP_EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("NEXT_EMPLOYEE_ID")] public string NEXT_EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("NEXT_EMPLOYEE")] public string? NEXT_EMPLOYEE { get; set; }
        [JsonPropertyName("EMPLOYEE_ID_APPROVED")] public string EMPLOYEE_ID_APPROVED { get; set; } = string.Empty;

        /*---------- Các cột Join ------------*/
        [JsonPropertyName("EMPLOYEE_NAME")] public string EMPLOYEE_NAME { get; set; } = string.Empty;
        [JsonPropertyName("WORK_EMAIL")] public string WORK_EMAIL { get; set; } = string.Empty;
        [JsonPropertyName("LEAVE_REASON_NAME")] public string LEAVE_REASON_NAME { get; set; } = string.Empty;
        [JsonPropertyName("JOB_TRAN_STATUS_NAME")] public string JOB_TRAN_STATUS_NAME { get; set; } = string.Empty;
        [JsonPropertyName("PR_ORGANIZATION_NAME")] public string PR_ORGANIZATION_NAME { get; set; } = string.Empty;
        [JsonPropertyName("POSITION_NAME")] public string POSITION_NAME { get; set; } = string.Empty;
        [JsonPropertyName("STEP_EMPLOYEE_NAME")] public string STEP_EMPLOYEE_NAME { get; set; } = string.Empty;
        [JsonPropertyName("NEXT_EMPLOYEE_NAME")] public string NEXT_EMPLOYEE_NAME { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_ID_CHECK_NAME")] public string EMPLOYEE_ID_CHECK_NAME { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_ID_APPROVED_NAME")] public string EMPLOYEE_ID_APPROVED_NAME { get; set; } = string.Empty;
        [JsonPropertyName("LIST_VIEW")] public string LIST_VIEW { get; set; } = string.Empty;
        [JsonPropertyName("LIST_STEP")] public string LIST_STEP { get; set; } = string.Empty;
        [JsonPropertyName("STEP_NOW")] public string STEP_NOW { get; set; } = string.Empty;
        [JsonPropertyName("PR_ORGANIZATION_NAME_EN")] public string PR_ORGANIZATION_NAME_EN { get; set; } = string.Empty;
        [JsonPropertyName("PR_ORGANIZATION_NAME_OTHER")] public string PR_ORGANIZATION_NAME_OTHER { get; set; } = string.Empty;

    }

}
