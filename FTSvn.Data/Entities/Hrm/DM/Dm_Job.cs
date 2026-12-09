using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FTSvn.Data.Entities.Hrm.DM
{
    [Table("DM_JOB")]
    public class Dm_Job
    {
        [Key]
        public string JOB_ID { get; set; } = string.Empty;
        public string JOB_NAME { get; set; } = string.Empty;
        public string JOB_CLASS_ID { get; set; } = string.Empty;
        public short ACTIVE { get; set; }
        public string USER_ID { get; set; } = string.Empty;
        public string PARTNER_ID { get; set; } = string.Empty;
        public decimal JOB_VALUE { get; set; }
        public decimal SHARE_RATE { get; set; }
        public string CONTRACT_NO { get; set; } = string.Empty;
        public string PR_DETAIL_ID { get; set; } = string.Empty;
        public string JOB_NAME_EN { get; set; } = string.Empty;
        public short BUDGET_BY_PERIOD { get; set; }
        public short REQUIRE_QUANTITY { get; set; }
        public string EXPENSE_ACCOUNT_ID { get; set; } = string.Empty;
        public short IS_PARENT { get; set; }
        public string MASTER_BILL { get; set; } = string.Empty;
        public string HOUSE_BILL { get; set; } = string.Empty;
    }
}
