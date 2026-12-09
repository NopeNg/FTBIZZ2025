namespace Share.JobTran
{
    public class StepRecord
    {
        public string EMPLOYEE_ID { get; set; } = string.Empty;
        public string JOB_TRAN_ID { get; set; } = string.Empty;
        public string PR_ORGANIZATION_ID { get; set; } = string.Empty;
        public string POSITION_ID { get; set; } = string.Empty;
        public int STEP_ID { get; set; }
        public string JOB_TRAN_STATUS_ID { get; set; } = string.Empty;
        public string STEP_EMPLOYEE_ID { get; set; } = string.Empty;
        public DateTime EFFECTIVE_DATE { get; set; }
        public DateTime EXPIRE_DATE { get; set; }
        public bool IS_OVER_STEP { get; set; }
        public bool IS_DEFAUT { get; set; }
        public string STEP_EMPLOYEE_NAME { get; set; } = string.Empty;
        public string WORK_EMAIL { get; set; } = string.Empty;
        public bool IS_LINE_MANAGER { get; set; }
        public string GROUP_MANAGER_ID { get; set; } = string.Empty;
        public string LIST_EMPLOYEE_ID { get; set; } = string.Empty;
        public bool IS_AUTHORIZED { get; set; }
        public string STATUS_AUTHORIZED { get; set; } = string.Empty;
        public bool ACTIVE { get; set; }
        public bool IS_SEND_EMAIL { get; set; }
        public bool IS_SEND_FCM { get; set; }
        public bool IS_ZALO { get; set; }
        public bool IS_WECOM { get; set; }
        public bool IS_ATTACH_FILE { get; set; }
        public string LIST_EMAIL_CC { get; set; } = string.Empty;
    }
}
