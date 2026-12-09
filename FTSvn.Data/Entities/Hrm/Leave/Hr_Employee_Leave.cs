using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTSvn.Data.Entities.Hrm.Leave
{
    [Table("HR_EMPLOYEE_LEAVE")]
    public class Hr_Employee_Leave
    {
        [Key] public Guid PR_KEY { get; set; }
        public Guid FR_KEY { get; set; } = Guid.Empty;
        [Required] public string EMPLOYEE_ID { get; set; } = string.Empty;
        [Required] public DateTime LEAVE_DATE { get; set; }
        [Required] public string LOT { get; set; } = string.Empty;
        public string LEAVE_REASON_ID { get; set; } = string.Empty;
        public string COMMENTS { get; set; } = string.Empty;
        public decimal LEAVE_NUM_DAY { get; set; } = 0m;
        public string USER_ID { get; set; } = string.Empty;
        public string STATUS_LEAVE { get; set; } = string.Empty;
        public string SUB_EMPLOYEE_ID { get; set; } = string.Empty;
        public decimal LEAVE_HOUR { get; set; } = 0m;
        public string LOCAL_NETWORK { get; set; } = string.Empty;

    }
}
