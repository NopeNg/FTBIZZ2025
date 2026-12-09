using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FTSvn.Data.Entities.Hrm.Hr
{
    [Table("HR_TRAINING_EMPLOYEE")]
    [Index(nameof(EMPLOYEE_ID), Name = "IX_Employee_Id")]
    public class Hr_Training_Employee
    {
        [Key] public string? PR_KEY { get; set; }

        [Column("TRAIN_NO_TRAINING_COURSE")]
        public string? TRAN_NO_TRAINING_COURSE { get; set; }

        [Column("EMPLOYEE_ID")]
        public string? EMPLOYEE_ID { get; set; }

        [Column("START_DATE_RED")]
        public DateTime? START_DATE_RED { get; set; }

        [Column("STATUS_TRAINING")]
        public string? STATUS_TRAINING { get; set; }

        [Column("IS_COMMIT")]
        public short IS_COMMIT { get; set; }

        [Column("LEVEL_TRAINING_ID")]
        public string? LEVEL_TRAINING_ID { get; set; }

        [Column("IS_PASS")]
        public short IS_PASS { get; set; }

        [Column("ACTUAL_COST_A_EM_PAY")]
        public decimal ACTUAL_COST_A_EM_PAY { get; set; }

        [Column("ACTUAL_COST_A_EM_PAID")]
        public decimal ACTUAL_COST_A_EM_PAID { get; set; }

        [Column("COMMENTS")]
        public string? COMMENTS { get; set; }

        [Column("USER_ID")]
        public string? USER_ID { get; set; }

        [Column("CONTENT_TRAINING_ID")]
        public string? CONTENT_TRAINING_ID { get; set; }

        [Column("POINT")]
        public decimal POINT { get; set; }

        [Column("IS_JOIN")]
        public short IS_JOIN { get; set; }

        [Column("COMMIT_NO")]
        public string? COMMIT_NO { get; set; }

        [Column("SOURCE_TYPE")]
        public string? SOURCE_TYPE { get; set; }

        [Column("IS_CERTIFICATION")]
        public short IS_CERTIFICATION { get; set; }

        [Column("TRA_EMP_EX1")]
        public string? TRA_EMP_EX1 { get; set; }

        [Column("TRA_EMP_EX2")]
        public string? TRA_EMP_EX2 { get; set; }

        [Column("TRA_EMP_EX3")]
        public string? TRA_EMP_EX3 { get; set; }

        [Column("TRA_EMP_EX4")]
        public string? TRA_EMP_EX4 { get; set; }

        [Column("TRA_EMP_EX5")]
        public string? TRA_EMP_EX5 { get; set; }

        [Column("TRA_EMP_EX6")]
        public string? TRA_EMP_EX6 { get; set; }

        [Column("TRA_EMP_DATE_EX")]
        public DateTime? TRA_EMP_DATE_EX { get; set; }

        [Column("COMMIT_DATE")]
        public DateTime? COMMIT_DATE { get; set; }

        [Column("COMMIT_EXP")]
        public DateTime? COMMIT_EXP { get; set; }

        [Column("IS_EMPLOYEE_JOIN")]
        public bool IS_EMPLOYEE_JOIN { get; set; }

        [Column("MEMBER_CODE")]
        public string? MEMBER_CODE { get; set; }

        [Column("IS_SEND")]
        public bool IS_SEND { get; set; }

        [Column("EMP_STAGE_ID")]
        public string? EMP_STAGE_ID { get; set; }

        [Column("OBTAIN_STAGE_DATE")]
        public DateTime OBTAIN_STAGE_DATE { get; set; }

        [Column("EXPIRE_STAGE_DATE")]
        public DateTime EXPIRE_STAGE_DATE { get; set; }
    }
}
