using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FTSvn.Data.Entities.Hrm.Hr
{
    [Table("HR_EMPLOYEE_HISTORY")]
    [Index(nameof(EMPLOYEE_ID), Name = "IX_Employee_Id")]

    public class Hr_Employee_History
    {
        [Key]
        [Column("PR_KEY")]
        public Guid PR_KEY { get; set; }

        [Column("EMPLOYEE_ID")]
        public string EMPLOYEE_ID { get; set; } = string.Empty;

        [Column("START_DATE")]
        public DateTime? START_DATE { get; set; }

        [Column("END_DATE")]
        public DateTime? END_DATE { get; set; }

        [Column("WORK_HISTORY")]
        public string? WORK_HISTORY { get; set; }

        [Column("HISTORY_NO")]
        public string? HISTORY_NO { get; set; }

        [Column("POSITION")]
        public string? POSITION { get; set; }

        [Column("SALARY_POINT1")]
        public decimal SALARY_POINT1 { get; set; }

        [Column("SALARY_POINT2")]
        public decimal SALARY_POINT2 { get; set; }

        [Column("SALARY_POINT3")]
        public decimal SALARY_POINT3 { get; set; }

        [Column("COMMENT")]
        public string? COMMENT { get; set; }

        [Column("SALARY_AMOUNT1")]
        public decimal SALARY_AMOUNT1 { get; set; }

        [Column("SALARY_AMOUNT2")]
        public decimal SALARY_AMOUNT2 { get; set; }

        [Column("ORGANIZATION_ID")]
        public string? ORGANIZATION_ID { get; set; }

        [Column("DEPARTMENTS")]
        public string? DEPARTMENTS { get; set; }

        [Column("DESC_OF_WORK")]
        public string? DESC_OF_WORK { get; set; }

        [Column("REASON_OFF")]
        public string? REASON_OFF { get; set; }

        [Column("STRING_HISTORY_1")]
        public string? STRING_HISTORY_1 { get; set; }

        [Column("STRING_HISTORY_2")]
        public string? STRING_HISTORY_2 { get; set; }

        [Column("WORK_HISTORY_OTHER")]
        public string? WORK_HISTORY_OTHER { get; set; }

        [Column("POSITION_OTHER")]
        public string? POSITION_OTHER { get; set; }

    }
}
