using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.JobTran
{
    [Table("JT_BRANCH_STEP")]
    public class JT_Branch_Step
    {
        [Key] public Guid PR_KEY { get; set; }
        public string BRANCH_ID { get; set; } = string.Empty;
        public string STEP_STATUS { get; set; } = string.Empty;
        public string ROLE_ID { get; set; } = string.Empty;
        public string STEP_TYPE { get; set; } = string.Empty;
        public int LIST_ORDER { get; set; }
        public bool IS_OVER_STEP { get; set; }
        public bool IS_DEFAUT { get; set; }
        public bool IS_ACTIVE { get; set; }
        public bool IS_REQUIRE { get; set; }
        public bool IS_SEND_EMAIL { get; set; }
        public bool IS_SEND_FCM { get; set; }
        public bool IS_ZALO { get; set; }
        public bool IS_WECOM { get; set; }
        public string LIST_EMAIL_CC { get; set; } = string.Empty;
        public bool IS_ATTACH_FILE { get; set; }
    }
}
