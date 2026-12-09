using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTSvn.Data.Entities.JobTran
{
    [Table("JOB_TRAN_STATUS")]
    public class Job_Tran_Step
    {
        [Key] public Guid PR_KEY { get; set; }
        [Required] public string? JOB_TRAN_ID { get; set; }
        public short? STEP_ORDER { get; set; }
        public string? STEP_ID { get; set; }
        public string? STEP_NAME { get; set; }
        public string? STEP_NAME_EN { get; set; }
        public string? STEP_NAME_CHINA { get; set; }
        public string? STEP_NAME_JP { get; set; }
        public string? STEP_NAME_OTHER { get; set; }
        public string? ROLE_ID { get; set; }
        public string? STEP_TYPE { get; set; }
        public string? JOB_TRAN_STATUS_ID { get; set; }
        public DateTime EFFECTIVE_DATE { get; set; }
        public string? LIST_EMAIL_CC { get; set; }
        public string? USER_ID { get; set; }
        public bool ACTIVE { get; set; }
        public bool IS_APPROVED { get; set; }
        public bool IS_ZALO { get; set; }
        public bool IS_SEND_EMAIL { get; set; }
        public bool IS_SEND_FCM { get; set; }
        public bool IS_WECOM { get; set; }
        public bool IS_ATTACH_FILE { get; set; }
        public bool IS_OVER_STEP { get; set; }
        public bool IS_DEFAUT { get; set; }
        public bool IS_ACTIVE { get; set; }
        public bool IS_AUTHORIZED { get; set; }
        public string? STATUS_AUTHORIZED { get; set; }
        [NotMapped] public string? JOB_TRAN_NAME { get; set; }
        [NotMapped] public string? ROLE_NAME { get; set; }
        [NotMapped] public string? ROLE_NAME_EN { get; set; }
        [NotMapped] public string? ROLE_NAME_CHINA { get; set; }
        [NotMapped] public string? ROLE_NAME_OTHER { get; set; }
        [NotMapped] public string? STEP_TYPE_NAME { get; set; }
        [NotMapped] public string? STATUS_NAME { get; set; }

    }
}
