using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace FTSvn.Data.Entities.Hrm.Hr
{
    [Table("HR_EMPLOYEE_EDUCATION")]
    [Index(nameof(EMPLOYEE_ID), Name = "IX_Employee_Id")]
    public class Hr_Employee_Education
    {
        [Key]
        [Column("PR_KEY")]
        public Guid PR_KEY { get; set; }

        [Column("EMPLOYEE_ID")]
        public string EMPLOYEE_ID { get; set; } = string.Empty;

        [Column("EDUCATION_ID")]
        public string EDUCATION_ID { get; set; } = string.Empty;

        [Column("SCHOOL_NAME")]
        public string? SCHOOL_NAME { get; set; }

        [Column("DEPARTMENT_NAME")]
        public string? DEPARTMENT_NAME { get; set; }

        [Column("SPECIALIZATION")]
        public string? SPECIALIZATION { get; set; }

        [Column("YEAR_START")]
        public string? YEAR_START { get; set; }

        [Column("YEAR_END")]
        public string? YEAR_END { get; set; }

        [Column("RESULTS")]
        public string? RESULTS { get; set; }

        [Column("COMMENTS")]
        public string? COMMENTS { get; set; }

        [Column("START_DATE")]
        public DateTime? START_DATE { get; set; }

        [Column("END_DATE")]
        public DateTime? END_DATE { get; set; }

        [Column("EDUCATION_TYPE")]
        public string? EDUCATION_TYPE { get; set; }

        [Column("EDUCATION_STATUS")]
        public string? EDUCATION_STATUS { get; set; }

        [Column("EDU_HAND_IN_DATE")]
        public DateTime? EDU_HAND_IN_DATE { get; set; }

        [Column("EDU_HAND_IN_RC_NO")]
        public string? EDU_HAND_IN_RC_NO { get; set; }

        [Column("EDU_PAY_DATE")]
        public DateTime? EDU_PAY_DATE { get; set; }

        [Column("EDU_PAY_RC_NO")]
        public string? EDU_PAY_RC_NO { get; set; }

        [Column("RANK")]
        public int? RANK { get; set; }

        [Column("SPECIALIZATION_ID")]
        public string? SPECIALIZATION_ID { get; set; }

        [Column("EDUCATION_RESULTS_ID")]
        public string? EDUCATION_RESULTS_ID { get; set; }

        [Column("HR_TRANING_FORM_ID")]
        public string? HR_TRANING_FORM_ID { get; set; }

        [Column("HR_UNIVERSITY_ID")]
        public string? HR_UNIVERSITY_ID { get; set; }

        [Column("NATIONALITY_ID")]
        public string? NATIONALITY_ID { get; set; }

        [Column("EDU_MAX")]
        public short? EDU_MAX { get; set; }

        [Column("COMMENT_EX1")]
        public string? COMMENT_EX1 { get; set; }

        [Column("COMMENT_EX2")]
        public string? COMMENT_EX2 { get; set; }

        [Column("COMMENT_EX3")]
        public string? COMMENT_EX3 { get; set; }
    }
}