using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FTSvn.Data.Entities.Hrm.Hr
{
    [Table("HR_EMPLOYEE_REWARDS_FAULTS")]

    public class Hr_Employee_Rewards
    {
        [Key]
        [Column("PR_KEY")]
        public Guid? PR_KEY { get; set; }

        [Column("EMPLOYEE_ID")]
        public string EMPLOYEE_ID { get; set; } = string.Empty;

        [Column("TYPE_RF")]
        public string TYPE_RF { get; set; } = string.Empty;

        [Column("DATE_CREATE")]
        public DateTime? DATE_CREATE { get; set; }

        [Column("NUM_DEC")]
        public string NUM_DEC { get; set; } = string.Empty;

        [Column("DATE_DEC")]
        public DateTime? DATE_DEC { get; set; }

        [Column("COMMENT")]
        public string COMMENT { get; set; } = string.Empty;

        [Column("REASON_PRAISE")]
        public string REASON_PRAISE { get; set; } = string.Empty;

        [Column("FORM_OF_PRAISE")]
        public string FORM_OF_PRAISE { get; set; } = string.Empty;

        [Column("PRAISE_VALUE")]
        public decimal? PRAISE_VALUE { get; set; }

        [Column("PRAISE_STATUS")]
        public string PRAISE_STATUS { get; set; } = string.Empty;

        [Column("RANK")]
        public int RANK { get; set; }

        [Column("GROUP_REWARDS_FAULTS_ID")]
        public string GROUP_REWARDS_FAULTS_ID { get; set; } = string.Empty;

        [Column("EMPLOYEE_ID_MAKE_RECORD")]
        public string EMPLOYEE_ID_MAKE_RECORD { get; set; } = string.Empty;

        [Column("FORM_REWARDS_FAULTS_ID")]
        public string FORM_REWARDS_FAULTS_ID { get; set; } = string.Empty;

        [Column("COMMENT1")]
        public string COMMENT1 { get; set; } = string.Empty;

        [Column("COMMENT2")]
        public string COMMENT2 { get; set; } = string.Empty;

        [Column("COMMENT3")]
        public string COMMENT3 { get; set; } = string.Empty;

        [Column("COMMENT4")]
        public string COMMENT4 { get; set; } = string.Empty;

        [Column("COMMENT5")]
        public string COMMENT5 { get; set; } = string.Empty;

        [Column("NUM_MONTH")]
        public int NUM_MONTH { get; set; }
    }
}