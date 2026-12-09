using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Hrm.TK
{
    [Table("HR_TIME_CHECKINOUT_MAP")]
    public class Hr_Time_Checkinout_Map
    {
        [Key] public Guid PR_KEY { get; set; }
        public string EMPLOYEE_ID { get; set; } = string.Empty;
        public DateTime TIME_CHECK { get; set; }
        public DateTime DATE_CHECK { get; set; }
        public string CHECK_TYPE { get; set; } = string.Empty;
        public string MAP_X { get; set; } = string.Empty;
        public string MAP_Y { get; set; } = string.Empty;
        public string MAP_Z { get; set; } = string.Empty;
        public string ADRRESS_MAP { get; set; } = string.Empty;
        public string CHECK_STATUS { get; set; } = string.Empty;
        public string CHECK_COMMENT { get; set; } = string.Empty;
        public DateTime TIM_CHECK_FULL { get; set; }
        public decimal ADJ_MINUTE { get; set; }
        public bool IS_ONLINE { get; set; }
        public string EXTRA_STRING_1 { get; set; } = string.Empty;
        public byte[]? IMAGES { get; set; }
        public DateTime DATE_CREATE { get; set; }
        public DateTime DATE_MODIFILE { get; set; }
        public string REASON_ERR_TIMESHEET { get; set; } = string.Empty;

        /*-------- Các cột cần dùng cho quy trình duyệt ---------*/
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
        public string APPROVED_EMPLOYEE_ID { get; set; } = string.Empty;
        public int YEAR_PERIOD { get; set; }
        public int MONTH_PERIOD { get; set; }

    }
}
