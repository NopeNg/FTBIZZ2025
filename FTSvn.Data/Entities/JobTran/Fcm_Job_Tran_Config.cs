using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.JobTran
{
    [Table("FCM_JOB_TRAN_CONFIG")]
    public class Fcm_Job_Tran_Config
    {
        [Key] public string FCM_TEMPLATE_ID { get; set; } = string.Empty;
        public string FCM_TEMPLATE_NAME { get; set; } = string.Empty;
        public string JOB_TRAN_ID { get; set; } = string.Empty;
        public string FCM_TITLE { get; set; } = string.Empty;
        public string FCM_ICON_URL { get; set; } = string.Empty;
        public string LIST_COL_USING { get; set; } = string.Empty;
        public string FCM_TEMPLATE_CONTENT { get; set; } = string.Empty;
        public bool ACTIVE { get; set; }
        public DateTime CREATED_DATE { get; set; }
        public string USER_ID { get; set; } = string.Empty;
        public string TYPE_PLAN { get; set; } = string.Empty;
        public string ZBS_TEMPLATE_ID { get; set; } = string.Empty;
        public string ZBS_TEMPLATE_NAME { get; set; } = string.Empty;
        public string ZBS_ICON_LIGHT_MODE { get; set; } = string.Empty;
        public string ZBS_ICON_DARK_MODE { get; set; } = string.Empty;
        public string URL_BUTTON { get; set; } = string.Empty;
        public string ZBS_BUTTON_TITLE { get; set; } = string.Empty;
    }
}
