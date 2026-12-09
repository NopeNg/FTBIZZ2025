using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FTSvn.Data.Entities.Hrm.Hr
{
    [Table("HR_EMPLOYEE_CONTRACT")]
    [Index(nameof(EMPLOYEE_ID), Name = "IX_Employee_Id")]
    public class Hr_Employee_Contract
    {
        [Key]
        [Column("PR_KEY")]
        public Guid? PR_KEY { get; set; }

        [Column("EMPLOYEE_ID")]
        public string? EMPLOYEE_ID { get; set; }

        [Column("CONTRACT_TYPE_ID")]
        public string? CONTRACT_TYPE_ID { get; set; }

        [Column("START_DATE")]
        public DateTime? START_DATE { get; set; }

        [Column("END_DATE")]
        public DateTime? END_DATE { get; set; }

        [Column("COMMENTS")]
        public string? COMMENTS { get; set; }

        [Column("CONTRACT_NO")]
        public string? CONTRACT_NO { get; set; }

        [Column("CONTRACT_DATE")]
        public DateTime? CONTRACT_DATE { get; set; }

        [Column("CONTRACT_PERIOD")]
        public short? CONTRACT_PERIOD { get; set; }

        [Column("DUTY_RATE")]
        public decimal? DUTY_RATE { get; set; }

        [Column("ORGANIZATION_ID")]
        public string? ORGANIZATION_ID { get; set; }

        [Column("EXTRA_STRING_1")]
        public string? EXTRA_STRING_1 { get; set; }

        [Column("EXTRA_STRING_2")]
        public string? EXTRA_STRING_2 { get; set; }

        [Column("EXTRA_STRING_3")]
        public string? EXTRA_STRING_3 { get; set; }

        [Column("REVIEW_RESULT")]
        public string? REVIEW_RESULT { get; set; }

        [Column("IS_SALARY_NET")]
        public short? IS_SALARY_NET { get; set; }

        [Column("STATUS_APPROVE")]
        public string? STATUS_APPROVE { get; set; }

        [Column("POINT_EVALUATION")]
        public decimal? POINT_EVALUATION { get; set; }

        [Column("MODIFIED_DATE")]
        public DateTime? MODIFIED_DATE { get; set; }

        [Column("LOCAL_NETWORK")]
        public string? LOCAL_NETWORK { get; set; }

        [Column("CONTRACT_PROGRESS_ID")]
        public string? CONTRACT_PROGRESS_ID { get; set; }

        [Column("EXTRA_STRING_4")]
        public string? EXTRA_STRING_4 { get; set; }

        [Column("EXTRA_STRING_5")]
        public string? EXTRA_STRING_5 { get; set; }

        [Column("EXTRA_STRING_6")]
        public string? EXTRA_STRING_6 { get; set; }
    }
}
