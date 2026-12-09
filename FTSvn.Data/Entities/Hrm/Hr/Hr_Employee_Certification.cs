
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FTSvn.Data.Entities.Hrm.Hr
{
    [Table("HR_CERTIFICATION")]
    //[Index(nameof(EMPLOYEE_ID), Name = "IX_Employee_Id")]
    public class Hr_Employee_Certification
    {
        [Key]
        [Column("PR_KEY")]
        public Guid PR_KEY { get; set; }

        [Column("EMPLOYEE_ID")]
        public string? EMPLOYEE_ID { get; set; }

        [Column("CERTIFICATION_ID")]
        public string? CERTIFICATION_ID { get; set; }

        [Column("OBTAIN_DATE")]
        public DateTime? OBTAIN_DATE { get; set; }

        [Column("EXPIRE_DATE")]
        public DateTime? EXPIRE_DATE { get; set; }

        [Column("COMMENTS")]
        public string? COMMENTS { get; set; }

        [Column("SPECIALIZED_ID")]
        public string? SPECIALIZED_ID { get; set; }

        [Column("PLACE_OF_ISSUE")]
        public string? PLACE_OF_ISSUE { get; set; }

        [Column("RESULT_CERTIFICATION")]
        public string? RESULT_CERTIFICATION { get; set; }

        [Column("DATE_TRAINING_START")]
        public DateTime? DATE_TRAINING_START { get; set; }

        [Column("DATE_TRAINING_END")]
        public DateTime? DATE_TRAINING_END { get; set; }

        [Column("RANK")]
        public int RANK { get; set; }

        [Column("HR_CENTER_ID")]
        public string? HR_CENTER_ID { get; set; }

        [Column("FR_KEY")]
        public Guid FR_KEY { get; set; }

        [Column("CERTIFICATION")]
        public string? CERTIFICATION { get; set; }

        [Column("SPECIALIZED")]
        public string? SPECIALIZED { get; set; }

        [Column("NATIONALITY_ID")]
        public string? NATIONALITY_ID { get; set; }

        [Column("COMMENT_EX1")]
        public string? COMMENT_EX1 { get; set; }

        [Column("COMMENT_EX2")]
        public string? COMMENT_EX2 { get; set; }

        [Column("DATE_NOTE")]
        public DateTime? DATE_NOTE { get; set; }

        [Column("EDUCATION_TYPE")]
        public string? EDUCATION_TYPE { get; set; }

        [Column("ACTIVE")]
        public bool ACTIVE { get; set; }

        [Column("CERTIFICATION_NO")]
        public string? CERTIFICATION_NO { get; set; }

        [Column("STATUS")]
        public string? STATUS { get; set; }

    }
}
