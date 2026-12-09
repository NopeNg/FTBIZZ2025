using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Incosaf
{
    [Table("HR_PROJECT_JOB")]
    public class Hr_Project_Job
    {
        [Key]
        public string JOB_ID { get; set; } = string.Empty;
        public string JOB_NAME { get; set; } = string.Empty;
        public string EMPLOYEE_ID { get; set; } = string.Empty;
        public DateTime JOB_DATE_CREATE { get; set; }
        public DateTime JOB_DATE_MODIFIED { get; set; }
        public string JOB_TRAN_ID { get; set; } = string.Empty;
        public string JOB_TRAN_STATUS_ID { get; set; } = string.Empty;
        public string EMPLOYEE_ID_CHECK { get; set; } = string.Empty;
        public string EMPLOYEE_ID_APPROVED { get; set; } = string.Empty;
        public string PR_ORGANIZATION_ID { get; set; } = string.Empty;
        public string ORGANIZATION_ID { get; set; } = string.Empty;
        public DateTime JOB_DAY_START_PLAN { get; set; }
        public DateTime JOB_DAY_END_PLAN { get; set; }
        public string JOB_CONTENT { get; set; } = string.Empty;
        public string JOB_ADDRESS { get; set; } = string.Empty;
        public string PROVINCE_ID { get; set; } = string.Empty;
        public string DISTRICT_ID { get; set; } = string.Empty;
        public string COMMUNES_ID { get; set; } = string.Empty;
        public string LIST_EMPLOYEE_ID_JOIN { get; set; } = string.Empty;
        public string CUS_ID { get; set; } = string.Empty;
        public string CUS_NAME { get; set; } = string.Empty;
        public string CONTRACT_NO { get; set; } = string.Empty;
        public DateTime? CONTRACT_DATE { get; set; }
        public string CONTRACT_NAME { get; set; } = string.Empty;
        public decimal? CONTRACT_VALUE { get; set; }
        public DateTime TIME_CHECK_IN { get; set; }
        public DateTime TIME_CHECK_OUT { get; set; }
        public string ADRRESS_MAP_CHECKIN { get; set; } = string.Empty;
        public string ADRRESS_MAP_CHECKOUT { get; set; } = string.Empty;
        public string IMG_CHECKIN { get; set; } = string.Empty;
        public string IMG_CHECKOUT { get; set; } = string.Empty;
        public DateTime JOB_DAY_START { get; set; }
        public DateTime JOB_DAY_END { get; set; }
        public string JOB_RESULT { get; set; } = string.Empty;
        public bool JOB_IS_SUCCESS { get; set; }
        public string JOB_NOT_SUCCESS { get; set; } = string.Empty;
        public string JOB_PROGRESS { get; set; } = string.Empty;
        public string EMPLOYEE_ID_HEAD { get; set; } = string.Empty;
        public string STATUS_CONTRACT { get; set; } = string.Empty;
        public string ADDRESS_VERSION_ID { get; set; } = string.Empty;
    }
}
