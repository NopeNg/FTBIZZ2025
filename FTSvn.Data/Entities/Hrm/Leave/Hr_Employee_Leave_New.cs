using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Hrm.Leave
{
    [Table("HR_EMPLOYEE_LEAVE_NEW")]
    public class Hr_Employee_Leave_New
    {
        [Key] public Guid PR_KEY { get; set; }
        [Required] public Guid FR_KEY { get; set; } = Guid.Empty;
        [Required] public DateTime EFFECTIVE_DATE { get; set; }
        [Required] public string LEAVE_REASON_ID { get; set; } = string.Empty;
        public string EMPLOYEE_ID { get; set; } = string.Empty;
        public decimal HOUR { get; set; } = 0m;
        public string DESCRIPTION { get; set; } = string.Empty;
        public DateTime FROM_HOUR { get; set; }
        public DateTime TO_HOUR { get; set; }
        public string STATUS { get; set; } = string.Empty;
        public short ACTIVE { get; set; }
        public string USER_ID { get; set; } = string.Empty;
        public string USER_ID_MODIFIED { get; set; } = string.Empty;
        public DateTime DATE_CREATE { get; set; }
        public DateTime DATE_MODIFIED { get; set; }
        public string LOCAL_NETWORK { get; set; } = string.Empty;
        public string LOCAL_NETWORK_MODIFIED { get; set; } = string.Empty;
        public decimal EX_NUM_A1 { get; set; } = 0m;
        public decimal EX_NUM_A2 { get; set; } = 0m;
        public decimal EX_NUM_A3 { get; set; } = 0m;
        public string EX_TX_A1 { get; set; } = string.Empty;
        public string EX_TX_A2 { get; set; } = string.Empty;
        public string EX_TX_A3 { get; set; } = string.Empty;
        public short EX_CK_A1 { get; set; }
        public short EX_CK_A2 { get; set; }
        public short EX_CK_A3 { get; set; }
    }
}
