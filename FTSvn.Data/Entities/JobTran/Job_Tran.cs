using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.JobTran
{
    [Table("JOB_TRAN")]
    public class Job_Tran
    {
        [Key]
        public string JOB_TRAN_ID { get; set; } = string.Empty;
        public string JOB_TRAN_NAME { get; set; } = string.Empty;
        public string JOB_TRAN_GROUP_ID { get; set; } = string.Empty;
        public string USER_ID { get; set; } = string.Empty;
        public bool ACTIVE { get; set; }
        public string ORGANIZATION_ID { get; set; } = string.Empty;
        public bool IS_SHOW { get; set; }
        public string EXTRA_STRING_1 { get; set; } = string.Empty;
        public string EXTRA_STRING_2 { get; set; } = string.Empty;
        public string EXTRA_STRING_3 { get; set; } = string.Empty;
        public string EXTRA_STRING_4 { get; set; } = string.Empty;
        public decimal LIST_ORDER { get; set; }
        public string TABLE_NAME_TRAN { get; set; } = string.Empty;
        public string DEFAULT_GUI { get; set; } = string.Empty;
        public string? JSON_DIAGRAM { get; set; }
        public bool IS_CANCEL_FROM_APPROVED { get; set; }
        public bool IS_APPROVED_FROM_CANCEL { get; set; }
        public bool IS_ONLY_ONE_APPROVER { get; set; }
        public bool IS_USE_JT_BRANCH { get; set; }
    }
}
