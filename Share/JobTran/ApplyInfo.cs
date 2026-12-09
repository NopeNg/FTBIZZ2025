namespace Share.JobTran
{
    public class ApplyInfo
    {
        public string EMPLOYEE_ID { get; set; } = string.Empty;
        public string EMPLOYEE_NAME { get; set; } = string.Empty;
        public string PR_ORGANIZATION_ID { get; set; } = string.Empty;
        public string PR_ORGANIZATION_NAME { get; set; } = string.Empty;
        public string ORGANIZATION_ID { get; set; } = string.Empty;
        public string ORGANIZATION_NAME_DISPLAY { get; set; } = string.Empty;
        public string PR_PARENT_ORGANIZATION_ID { get; set; } = string.Empty;
        public string POSITION_ID { get; set; } = string.Empty;
        public string POSITION_NAME { get; set; } = string.Empty;
        public DateTime DATE_CHECK { get; set; } = DateTime.Today;
        public DateTime TIME_CHECK { get; set; } = DateTime.Now;
        public string EMPLOYEE_ID_CHECK { get; set; } = string.Empty;
        public string EMPLOYEE_NAME_CHECK { get; set; } = string.Empty;
        public string EMPLOYEE_ID_APPROVED { get; set; } = string.Empty;
        public string EMPLOYEE_NAME_APPROVED { get; set; } = string.Empty;
        public decimal ADJ_MINUTE { get; set; } = 0.00m;
        public string TIME_CHECK_STRING { get; set; } = string.Empty;
        public string LINE_MANAGER_ID { get; set; } = string.Empty;
        public string LINE_MANAGER_NAME { get; set; } = string.Empty;
        public string LINE_MANAGER_MAIL { get; set; } = string.Empty;
        public Guid FR_KEY_STEP { get; set; } = Guid.Empty;
    }
}
