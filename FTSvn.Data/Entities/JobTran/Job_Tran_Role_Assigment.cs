using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.JobTran
{
    [Table("JOB_TRAN_ROLE_ASSIGMENT")]
    public class Job_Tran_Role_Assigment
    {
        [Key] public Guid PR_KEY { get; set; }
        public string PR_ORGANIZATION_ID { get; set; } = string.Empty;
        public string LIST_CHILD_PR_ORGANIZATION_ID { get; set; } = string.Empty;
        public string EMPLOYEE_ID { get; set; } = string.Empty;
        public string POSITION_ID { get; set; } = string.Empty;
        public string ROLE_ID { get; set; } = string.Empty;
        public short ACTIVE { get; set; }
        public DateTime EFFECTIVE_DATE { get; set; }
        public string USER_ID { get; set; } = string.Empty;
        public short IS_VIEW { get; set; }
        public string PR_ORGANIZATION_POSITION { get; set; } = string.Empty;
        public string EMPLOYEE_LEVEL { get; set; } = string.Empty;
    }
}
