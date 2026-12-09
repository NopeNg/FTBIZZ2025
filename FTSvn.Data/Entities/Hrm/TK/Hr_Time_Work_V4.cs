using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FTSvn.Data.Entities.Hrm.TK
{
    [Table("HR_TIME_WORK_V4")]
    public class Hr_Time_Work_V4
    {
        [Key] public Guid PR_KEY { get; set; }
        public DateTime DATE_WORK { get; set; }
        public string EMPLOYEE_ID { get; set; } = string.Empty;
        public string TIME_WORK_TYPE_ID { get; set; } = string.Empty;
        public int USER_ENROLL_NUMBER { get; set; }
        public string ORGANIZATION_ID { get; set; } = string.Empty;
        public string PR_ORGANIZATION_ID { get; set; } = string.Empty;
        public string HR_PARENT_ORGANIZATION_ID { get; set; } = string.Empty;
        public string POSITION_ID { get; set; } = string.Empty;
        public string EMPLOYEE_LEVEL_ID { get; set; } = string.Empty;
        public string CONTRACT_TYPE_ID { get; set; } = string.Empty;
        public string SHIFT_ID { get; set; } = string.Empty;
        public string WORKDAY_TYPE { get; set; } = string.Empty;

        public DateTime? DATETIME_IN_1 { get; set; }
        public DateTime? DATETIME_OUT_1 { get; set; }
        public DateTime? DATETIME_IN_2 { get; set; }
        public DateTime? DATETIME_OUT_2 { get; set; }

        public string LEAVE_REASON_ID_1 { get; set; } = string.Empty;
        public string LEAVE_REASON_ID_2 { get; set; } = string.Empty;
        public string LEAVE_REASON_OTHER { get; set; } = string.Empty;

        public int COUNT_TIMECHECK { get; set; }
        public int COUNT_TIMECHECK_MANUAL { get; set; }

        public decimal WORK_DAY { get; set; }
        public decimal WORK_HOUR { get; set; }
        public decimal LATE_TIME_IN { get; set; }
        public decimal EARLY_TIME_OUT { get; set; }
        public short IS_LATE_IN { get; set; }
        public short IS_EARLY_OUT { get; set; }
        public decimal EX_OVER_TIME { get; set; }
        public decimal WORK_TIME { get; set; }
        public decimal DAYS_REG { get; set; }
    }
}
