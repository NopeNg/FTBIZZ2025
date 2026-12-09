using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FTSvn.Data.Entities.Hrm.Hr
{
    #nullable enable
    [Table("HR_NOTIFICATION")]
    public class Hr_Notification
    {
        [Key]
        public Guid PR_KEY { get; set; }
        public Guid? FR_KEY_STEP { get; set; }
        public string? TITLE { get; set; }
        public string? NOTIFICATION_GROUP_ID { get; set; }
        public string? NOTIFICATION_TYPE_ID { get; set; }
        public string? EMPLOYEE_ID { get; set; }
        public string? PR_ORGANIZATION_ID { get; set; }
        public string? POSITION_ID { get; set; }
        public string? CONTENTS { get; set; }
        public string? LIST_PR_ORGANIZATION_ID { get; set; }
        public string? LIST_POSITION_ID { get; set; }
        public string? LIST_EMPLOYEE_ID { get; set; }
        public string? BRIEFLY { get; set; }
        public bool IS_NOTICE { get; set; }
        public bool IS_NOTICE_ALL { get; set; }
        public string? IMAGE_LINK { get; set; }
        public int STEP_ID { get; set; }
        public string? STEP_EMPLOYEE_ID { get; set; }
        public string? EMPLOYEE_ID_CHECK { get; set; }
        public string? EMPLOYEE_ID_APPROVED { get; set; }
        public string? USER_ID { get; set; }
        public string? USER_ID_MODIFIED { get; set; }
        public DateTime? CREATED_DATE { get; set; }
        public DateTime? MODIFIED_DATE { get; set; }
        public short ACTIVE { get; set; }
        public bool IS_SURVEY { get; set; }
        public short IS_COMMENT { get; set; }
        public string? JOB_TRAN_ID { get; set; }
        public string? JOB_TRAN_STATUS_ID { get; set; }
    }
}
