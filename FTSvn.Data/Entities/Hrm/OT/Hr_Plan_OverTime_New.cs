using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Hrm.OT
{
    [Table("HR_PLAN_OVERTIME_NEW")]
    public class Hr_Plan_OverTime_New
    {
        [Key] public Guid PR_KEY { get; set; }
        [Required] public string EMPLOYEE_ID { get; set; } = string.Empty;
        [Required] public DateTime TIME_IN { get; set; }
        [Required] public DateTime TIME_OUT { get; set; }
        [Required] public Guid PR_KEY_CANCEL { get; set; }
        public string SHIFT_ID { get; set; } = string.Empty;
        public DateTime START_DATE { get; set; }
        public DateTime END_DATE { get; set; }
        public decimal OVER_TIME_REG { get; set; } = 0m;
        public decimal RATE_OT { get; set; } = 0m;
        public string COMMENT { get; set; } = string.Empty;
        public string COLUMN_TYPE_ID { get; set; } = string.Empty;
        public short IS_DG { get; set; }
        public short IS_CG { get; set; }
        public short IS_CN { get; set; }
        public string REASON { get; set; } = string.Empty;
        public string MSG_WARNING_AUTO { get; set; } = string.Empty;
        public string MSG_WARNING_MANUAL { get; set; } = string.Empty;
        public int OT_BREAK { get; set; }
        public bool IS_INCURRED { get; set; }
        public string OVERTIME_REASON_ID { get; set; } = string.Empty;
        public decimal EX_NUM_A1 { get; set; }
        public decimal EX_NUM_A2 { get; set; }
        public decimal EX_NUM_A3 { get; set; }
        public decimal EX_NUM_A4 { get; set; }
        public decimal EX_NUM_A5 { get; set; }
        public string EX_TX_A1 { get; set; } = string.Empty;
        public string EX_TX_A2 { get; set; } = string.Empty;
        public string EX_TX_A3 { get; set; } = string.Empty;
        public string EX_TX_A4 { get; set; } = string.Empty;
        public string EX_TX_A5 { get; set; } = string.Empty;
        public string EMPLOYEE_ID_RIS { get; set; } = string.Empty;
        public string USER_ID { get; set; } = string.Empty;
        public string USER_ID_MODIFIED { get; set; } = string.Empty;
        public string LOCAL_NETWORK { get; set; } = string.Empty;
        public DateTime DATE_CREATE { get; set; }
        public DateTime MODIFIED_DATE { get; set; }

        /*-------- Các cột cần dùng cho quy trình duyệt ---------*/
        public string TYPE_PLAN { get; set; } = string.Empty;
        public string EMPLOYEE_ID_REG { get; set; } = string.Empty;
        public string PR_ORGANIZATION_ID { get; set; } = string.Empty;
        public string POSITION_ID { get; set; } = string.Empty;
        public string JOB_TRAN_ID { get; set; } = string.Empty;
        public string JOB_TRAN_STATUS_ID { get; set; } = string.Empty;
        public Guid FR_KEY_STEP { get; set; }
        public int STEP_ID { get; set; }
        public int EMAIL_STEP_ID { get; set; }
        public string STEP_EMPLOYEE_ID { get; set; } = string.Empty;
        public string NEXT_EMPLOYEE_ID { get; set; } = string.Empty;
        public string EMPLOYEE_ID_CHECK { get; set; } = string.Empty;
        public string EMPLOYEE_ID_APPROVED { get; set; } = string.Empty;
        public string? NEXT_EMPLOYEE { get; set; }
        
    }
}
