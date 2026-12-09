using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Hrm.Hr
{
    [Table("HR_EMPLOYEE_HEALTH")]
    public class Hr_Employee_Health
    {

        [Key]
        [Column("PR_KEY")]
        public Guid PR_KEY { get; set; }

        [Column("EMPLOYEE_ID")]
        public string EMPLOYEE_ID { get; set; } = string.Empty;

        [Column("HEALTH_LEVEL")]
        public string? HEALTH_LEVEL { get; set; }

        [Column("BLOOD_TYPE")]
        public string? BLOOD_TYPE { get; set; }

        [Column("HEIGHT")]
        public string? HEIGHT { get; set; }

        [Column("WEIGHT")]
        public string? WEIGHT { get; set; }

        [Column("HEALTH_STATUS")]
        public string? HEALTH_STATUS { get; set; }

        [Column("COMMENTS")]
        public string? COMMENTS { get; set; }

        [Column("DISEASES")]
        public string? DISEASES { get; set; }

        [Column("EVALUATION_DATE")]
        public DateTime? EVALUATION_DATE { get; set; }

        [Column("DATE_END")]
        public DateTime? DATE_END { get; set; }

        [Column("EXAMINATION_NO")]
        public string? EXAMINATION_NO { get; set; }

        [Column("EXAMINATION_PLACE")]
        public string? EXAMINATION_PLACE { get; set; }

        [Column("CERTIFICATE_LINK")]
        public string? CERTIFICATE_LINK { get; set; }
    }
}
