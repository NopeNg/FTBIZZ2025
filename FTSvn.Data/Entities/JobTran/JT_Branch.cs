using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.JobTran
{
    [Table("JT_BRANCH")]
    public class JT_Branch
    {
        [Key] public string BRANCH_ID { get; set; } = string.Empty;
        public string BRANCH_NAME { get; set; } = string.Empty;
        public string JOB_TRAN_ID { get; set; } = string.Empty;
        public int BRANCH_ORDER { get; set; }
        public string DESCRIPTION { get; set; } = string.Empty;
        public string BRANCH_RULES { get; set; } = string.Empty;
        public string CONDITION { get; set; } = string.Empty;
        public bool ACTIVE { get; set; }
    }
}
