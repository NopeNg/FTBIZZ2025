using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Hrm.Leave
{
    [Table("HR_EMPLOYEE_LEAVE_ABOUT_NEW")]
    public class Hr_Employee_Leave_About_New
    {
        [Key] public Guid PR_KEY { get; set; }
        public string EMPLOYEE_ID { get; set; } = string.Empty;
        public string LEAVE_REASON_ID { get; set; } = string.Empty;
        public string COMMENTS { get; set; } = string.Empty;
        public DateTime RQ_DAY_START { get; set; }
        public DateTime RQ_END_START { get; set; }
        public decimal RQ_NUM_DAY { get; set; }
        public DateTime ACP_DATE { get; set; }
        public DateTime? ACP_DAY_START { get; set; }
        public DateTime? ACP_DAY_END { get; set; }
        public decimal ACP_NUM_DAY { get; set; }
        public decimal LEAVE_HOUR { get; set; }
        public string SUB_EMPLOYEE_ID { get; set; } = string.Empty;
        public string EXCLUDE_WORKDAY_ID { get; set; } = string.Empty;
        public short IS_HOLIDAY { get; set; }
        public string EMPLOYEE_ID_CHECK_OTHER { get; set; } = string.Empty;
        public string PROJECT_ID { get; set; } = string.Empty;
        public string USER_ID { get; set; } = string.Empty;
        public DateTime DATE_CREATED { get; set; }
        public DateTime DATE_MODIFILE { get; set; }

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
       
    }
}
