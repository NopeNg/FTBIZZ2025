using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace FTSvn.Data.Entities.Hrm.Leave
{
    #nullable enable
    [Table("HR_EMPLOYEE_LEAVE_ABOUT")]
    public class Hr_Employee_Leave_About
    {
        [Key] public Guid PR_KEY { get; set; }
        public Guid FR_KEY_UNEXPECTED_LEAVE { get; set; }
        public string LEAVE_NO { get; set; } = string.Empty;
        public string EMPLOYEE_ID { get; set; } = string.Empty;
        public string LEAVE_REASON_ID { get; set; } = string.Empty;
        public string COMMENTS { get; set; } = string.Empty;
        public DateTime RQ_DAY_START { get; set; }
        public DateTime RQ_END_START { get; set; }
        public decimal RQ_NUM_DAY { get; set; }
        public DateTime ACP_DATE { get; set; }
        public string ACP_EMPLOYEE_ID { get; set; } = string.Empty;
        public DateTime ACP_DAY_START { get; set; }
        public DateTime ACP_DAY_END { get; set; }
        public decimal ACP_NUM_DAY { get; set; }
        public string STATUS { get; set; } = string.Empty;
        public DateTime DATE_CREATE { get; set; }
        public DateTime DATE_ADD_NEW { get; set; }
        public DateTime DATE_MODIFILE { get; set; }
        public string USER_ID { get; set; } = string.Empty;
        public short LOT1 { get; set; }
        public short LOT2 { get; set; }
        public short IS_HOLIDAY { get; set; }
        public short IS_SEND_EMAIL { get; set; }
        public string EMAIL_TO { get; set; } = string.Empty;
        public string EMAIL_CC { get; set; } = string.Empty;
        public string EMAIL_BCC { get; set; } = string.Empty;
        public string SUB_EMPLOYEE_ID { get; set; } = string.Empty;
        public decimal LEAVE_HOUR { get; set; }
        public string LEAVE_EXTRA_1 { get; set; } = string.Empty;
        public string LEAVE_EXTRA_2 { get; set; } = string.Empty;
        public string LEAVE_EXTRA_3 { get; set; } = string.Empty;
        public string LEAVE_EXTRA_4 { get; set; } = string.Empty;
        public string VEHICLE_ID { get; set; } = string.Empty;
        public string USER_MODIFILE_ID { get; set; } = string.Empty;
        public DateTime? LEAVE_DATE_1 { get; set; }
        public DateTime? LEAVE_DATE_2 { get; set; }
        public DateTime? LEAVE_DATE_3 { get; set; }
        public decimal LEAVE_NUM_1 { get; set; }
        public decimal LEAVE_NUM_2 { get; set; }
        public decimal LEAVE_NUM_3 { get; set; }
        public string EXCLUDE_WORKDAY_ID { get; set; } = string.Empty;
        public string MSG_WARNING_AUTO { get; set; } = string.Empty;
        public string MSG_WARNING_MANUAL { get; set; } = string.Empty;
        public Guid PR_KEY_CANCEL { get; set; }
        public string LEAVE_REASON_TYPE_ID { get; set; } = string.Empty;
        public string SUB_LEAVE_REASON_ID { get; set; } = string.Empty;

        /* --------- Cột liên quan quy trình duyệt --------- */
        public int YEAR_PERIOD { get; set; }
        public int MONTH_PERIOD { get; set; }
        public string PR_ORGANIZATION_ID { get; set; } = string.Empty;
        public string POSITION_ID { get; set; } = string.Empty;
        public Guid FR_KEY_STEP { get; set; }
        public string JOB_TRAN_ID { get; set; } = string.Empty;
        public string JOB_TRAN_STATUS_ID { get; set; } = string.Empty;
        public string LEAVE_TYPE { get; set; } = string.Empty;
        public int STEP_ID { get; set; }
        public int EMAIL_STEP_ID { get; set; }
        public string EMPLOYEE_ID_REG { get; set; } = string.Empty;
        public string EMPLOYEE_ID_CHECK { get; set; } = string.Empty;
        public string STEP_EMPLOYEE_ID { get; set; } = string.Empty;
        public string NEXT_EMPLOYEE_ID { get; set; } = string.Empty;
        public string NEXT_EMPLOYEE { get; set; } = string.Empty;
        public string EMPLOYEE_ID_APPROVED { get; set; } = string.Empty;

    }
}
