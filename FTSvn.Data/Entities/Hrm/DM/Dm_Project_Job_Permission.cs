using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Hrm.DM
{
    [Table("DM_PROJECT_JOB_PERMISSION")]
    public class Dm_Project_Job_Permission
    {
        [Key]
        public string? EMPLOYEE_ID { get; set; }
        public string? LIST_PR_ORGANIZATION_ID { get; set; }
    }
}
