using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTSvn.Data.Entities.Hrm.Leave
{
    [Table("DM_HR_LEAVE_REASON")]
    public class Dm_Hr_Leave_Reason
    {
        [Key]
        public string? LEAVE_REASON_ID { get; set; }
        public string? LEAVE_REASON_NAME { get; set; }
        public string? SHORT_NAME { get; set; }
        public string? HR_REASON_TYPE { get; set; }
        public string? HR_UNIT_REASON_TYPE { get; set; }
        public string? LEAVE_REASON_COLOR { get; set; }
        public Int16 IS_LEAVE { get; set; }
        public Int16 IS_PRIORITY { get; set; }
        public Int16 IS_NOT_OVERTIME { get; set; }
        public Int16 IS_OVERRIDE_SHIFT { get; set; }
        public decimal BREAK_TIME { get; set; }
        public decimal BREAK_TIME_TMP { get; set; }
        public string? LIST_WORK_DAY_TMP { get; set; }
        public string? LIST_WORKING_DAY { get; set; }
        public string? LEAVE_REASON_NAME_EN { get; set; }
        public string? LEAVE_REASON_NAME_OTHER { get; set; }
        public decimal QUANTITY_DAY_MONTH { get; set; }
        public decimal QUANTITY_DAY_YEAR { get; set; }
        public int QUANTITY_YEAR_INCREASE { get; set; }
        public decimal HOUR_BEFORE { get; set; }
        public decimal ADVENCE { get; set; }
        public Int16 ACTIVE { get; set; }
        public Int16 ACTIVE_WEB { get; set; }
        public string? USER_ID { get; set; }
        public int STT_WEB { get; set; }
        public string? UNIT_MEASUREMENT { get; set; }
    }
}
