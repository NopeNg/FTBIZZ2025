using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.JobTran
{
    [Table("JT_ROLE_SETUP")]
    public class JT_Role_Setup
    {
        [Key] public Guid PR_KEY { get; set; }
        public string JOB_TRAN_ID { get; set; } = string.Empty;
        public string ROLE_ID { get; set; } = string.Empty;
        public bool IS_SEND_EMAIL { get; set; }
        public bool IS_SEND_FCM { get; set; }
        public bool IS_ZALO { get; set; }
        public bool IS_WECOM { get; set; }
    }
}
