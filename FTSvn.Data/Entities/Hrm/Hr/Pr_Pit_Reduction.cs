using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FTSvn.Data.Entities.Hrm.Hr
{
    [Table("PR_PIT_REDUCTION")]
    public class Pr_Pit_Reduction
    {
        [Key]
        [Column("PR_KEY")]
        public Guid PR_KEY { get; set; }

        [Column("FR_KEY_CONTACT")]
        public Guid? FR_KEY_CONTACT { get; set; }

        [Column("EMPLOYEE_ID")]
        public string EMPLOYEE_ID { get; set; } = string.Empty;

        [Column("CONTACT_NAME")]
        public string? CONTACT_NAME { get; set; }

        [Column("CONTACT_SEX")]
        public string? CONTACT_SEX { get; set; }

        [Column("CONTACT_DOB")]
        public DateTime? CONTACT_DOB { get; set; }

        [Column("YEAR_BIRTH")]
        public int? YEAR_BIRTH { get; set; }

        [Column("RELATIONSHIP_ID")]
        public string? RELATIONSHIP_ID { get; set; }

        [Column("PERSONAL_DOC_TYPE_ID")]
        public string? PERSONAL_DOC_TYPE_ID { get; set; }

        [Column("PIT_IDENTITY_NO")]
        public string? PIT_IDENTITY_NO { get; set; }

        [Column("PIT_IDENTITY_ISSUE_PLACE")]
        public string? PIT_IDENTITY_ISSUE_PLACE { get; set; }

        [Column("PIT_IDENTITY_ISSUE_DATE")]
        public DateTime? PIT_IDENTITY_ISSUE_DATE { get; set; }

        [Column("PIT_PERSONAL_TAXCODE")]
        public string? PIT_PERSONAL_TAXCODE { get; set; }

        [Column("PIT_PERSONAL_TAXCODE_PLACE")]
        public string? PIT_PERSONAL_TAXCODE_PLACE { get; set; }

        [Column("PIT_PERSONAL_TAXCODE_DATE")]
        public DateTime? PIT_PERSONAL_TAXCODE_DATE { get; set; }

        [Column("PIT_NATIONALITY_ID")]
        public string? PIT_NATIONALITY_ID { get; set; }

        [Column("IS_BACK")]
        public int? IS_BACK { get; set; }

        [Column("START_DATE_BACK")]
        public DateTime? START_DATE_BACK { get; set; }

        [Column("IS_REDUCTION")]
        public int? IS_REDUCTION { get; set; }

        [Column("REDUCTION_DATE")]
        public DateTime? REDUCTION_DATE { get; set; }

        [Column("DAY_START")]
        public DateTime? DAY_START { get; set; }

        [Column("DAY_END")]
        public DateTime? DAY_END { get; set; }

        [Column("BC_NO")]
        public string? BC_NO { get; set; }

        [Column("BC_BOOK_NO")]
        public string? BC_BOOK_NO { get; set; }

        [Column("BC_BOOK_NATIONAL")]
        public string? BC_BOOK_NATIONAL { get; set; }

        [Column("BC_BOOK_PROVINCES")]
        public string? BC_BOOK_PROVINCES { get; set; }

        [Column("BC_BOOK_DISTRICT")]
        public string? BC_BOOK_DISTRICT { get; set; }

        [Column("BC_BOOK_COMMUNES")]
        public string? BC_BOOK_COMMUNES { get; set; }

        [Column("BC_BOOK_PROVINCE_ID")]
        public string? BC_BOOK_PROVINCE_ID { get; set; }

        [Column("BC_BOOK_DISTRICT_ID")]
        public string? BC_BOOK_DISTRICT_ID { get; set; }

        [Column("BC_BOOK_COMMUNES_ID")]
        public string? BC_BOOK_COMMUNES_ID { get; set; }

        [Column("COMMENTS")]
        public string? COMMENTS { get; set; }

        [Column("PIT_NUM_A1")]
        public decimal? PIT_NUM_A1 { get; set; }

        [Column("PIT_NUM_A2")]
        public decimal? PIT_NUM_A2 { get; set; }

        [Column("PIT_NUM_A3")]
        public decimal? PIT_NUM_A3 { get; set; }

        [Column("PIT_NUM_A4")]
        public decimal? PIT_NUM_A4 { get; set; }

        [Column("PIT_NUM_A5")]
        public decimal? PIT_NUM_A5 { get; set; }

        [Column("PIT_TX_A1")]
        public string? PIT_TX_A1 { get; set; }

        [Column("PIT_TX_A2")]
        public string? PIT_TX_A2 { get; set; }

        [Column("PIT_TX_A3")]
        public string? PIT_TX_A3 { get; set; }

        [Column("PIT_TX_A4")]
        public string? PIT_TX_A4 { get; set; }

        [Column("PIT_TX_A5")]
        public string? PIT_TX_A5 { get; set; }

        [Column("PIT_DT_A1")]
        public DateTime? PIT_DT_A1 { get; set; }

        [Column("PIT_DT_A2")]
        public DateTime? PIT_DT_A2 { get; set; }

        [Column("PIT_DT_A3")]
        public DateTime? PIT_DT_A3 { get; set; }

        [Column("PIT_DT_A4")]
        public DateTime? PIT_DT_A4 { get; set; }

        [Column("PIT_DT_A5")]
        public DateTime? PIT_DT_A5 { get; set; }
    }
}
