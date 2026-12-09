using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Share.Hrm.Hr
{
    public class Hr_Employee_Emergency_ContactViewModel
    {
        public string? EMPLOYEE_ID { get; set; }

        public string? CONTACT_NAME { get; set; }

        public string? MOBILE_PHONE { get; set; }

        public string? ADDRESS { get; set; }

        public string? RELATIONSHIP_ID { get; set; }

        public string? CONTACT_SEX { get; set; }

        public short? IS_DIE { get; set; }

        public int? YEAR_BIRTH { get; set; }
    }
    [Table("HR_EMPLOYEE_EMERGENCY_CONTACT")]
    public class Hr_Employee_Emergency_Contact_View
    {
        [Key]
        [JsonPropertyName("PR_KEY")]
        public Guid? PR_KEY { get; set; }

        [JsonPropertyName("EMPLOYEE_ID")]
        public string? EMPLOYEE_ID { get; set; }

        [JsonPropertyName("CONTACT_NAME")]
        public string? CONTACT_NAME { get; set; }

        [JsonPropertyName("RELATIONSHIP")]
        public string? RELATIONSHIP { get; set; }

        [JsonPropertyName("HOME_PHONE")]
        public string? HOME_PHONE { get; set; }

        [JsonPropertyName("WORK_PHONE")]
        public string? WORK_PHONE { get; set; }

        [JsonPropertyName("MOBILE_PHONE")]
        public string? MOBILE_PHONE { get; set; }

        [JsonPropertyName("EMAIL")]
        public string? EMAIL { get; set; }

        [JsonPropertyName("ADDRESS")]
        public string? ADDRESS { get; set; }

        [JsonPropertyName("CONTACT_DOB")]
        public DateTime? CONTACT_DOB { get; set; }

        [JsonPropertyName("IS_PIT_REDUCTION")]
        public short? IS_PIT_REDUCTION { get; set; }

        [JsonPropertyName("PROFESSION_POSITON")]
        public string? PROFESSION_POSITON { get; set; }

        [JsonPropertyName("WORK_PLACE")]
        public string? WORK_PLACE { get; set; }

        [JsonPropertyName("PARTY_MEMBER")]
        public string? PARTY_MEMBER { get; set; }

        [JsonPropertyName("RESIDENCE")]
        public string? RESIDENCE { get; set; }

        [JsonPropertyName("IS_EMERGENCY_CONTACT")]
        public short? IS_EMERGENCY_CONTACT { get; set; }

        [JsonPropertyName("IS_FAMILY_MEMBER")]
        public short? IS_FAMILY_MEMBER { get; set; }

        [JsonPropertyName("RELATIONSHIP_ID")]
        public string? RELATIONSHIP_ID { get; set; }

        [JsonPropertyName("CONTACT_SEX")]
        public string? CONTACT_SEX { get; set; }

        [JsonPropertyName("IS_DIE")]
        public short? IS_DIE { get; set; }

        [JsonPropertyName("YEAR_DIE")]
        public DateTime? YEAR_DIE { get; set; }

        [JsonPropertyName("COMMENT")]
        public string? COMMENT { get; set; }

        [JsonPropertyName("BC_NO")]
        public string? BC_NO { get; set; }

        [JsonPropertyName("BC_BOOK_NO")]
        public string? BC_BOOK_NO { get; set; }

        [JsonPropertyName("BC_BOOK_NATIONAL")]
        public string? BC_BOOK_NATIONAL { get; set; }

        [JsonPropertyName("BC_BOOK_PROVINCES")]
        public string? BC_BOOK_PROVINCES { get; set; }

        [JsonPropertyName("BC_BOOK_DISTRICT")]
        public string? BC_BOOK_DISTRICT { get; set; }

        [JsonPropertyName("BC_BOOK_COMMUNES")]
        public string? BC_BOOK_COMMUNES { get; set; }

        [JsonPropertyName("PERSONAL_TAXCODE_CONTACT")]
        public string? PERSONAL_TAXCODE_CONTACT { get; set; }

        [JsonPropertyName("IDENTITY_NO")]
        public string? IDENTITY_NO { get; set; }

        [JsonPropertyName("YEAR_BIRTH")]
        public int? YEAR_BIRTH { get; set; }

        [JsonPropertyName("IS_OVERSEA")]
        public short? IS_OVERSEA { get; set; }

        [JsonPropertyName("EX_NUM_A1")]
        public decimal? EX_NUM_A1 { get; set; }

        [JsonPropertyName("EX_NUM_A2")]
        public decimal? EX_NUM_A2 { get; set; }

        [JsonPropertyName("EX_NUM_A3")]
        public decimal? EX_NUM_A3 { get; set; }

        [JsonPropertyName("EX_TX_A1")]
        public string? EX_TX_A1 { get; set; }

        [JsonPropertyName("EX_TX_A2")]
        public string? EX_TX_A2 { get; set; }

        [JsonPropertyName("EX_TX_A3")]
        public string? EX_TX_A3 { get; set; }

        [JsonPropertyName("EX_DT_A1")]
        public DateTime? EX_DT_A1 { get; set; }

        [JsonPropertyName("EX_DT_A2")]
        public DateTime? EX_DT_A2 { get; set; }

        [JsonPropertyName("EX_DT_A3")]
        public DateTime? EX_DT_A3 { get; set; }

        // Additional columns
        [JsonPropertyName("CONTACT_AGE")]
        public decimal? CONTACT_AGE { get; set; }

        [JsonPropertyName("INDEX_VIEW")]
        public short? INDEX_VIEW { get; set; }

        [JsonPropertyName("IS_NOT_IN_LAW")]
        public short? IS_NOT_IN_LAW { get; set; }

        [JsonPropertyName("EMPLOYEE_NAME")]
        public string? EMPLOYEE_NAME { get; set; }

        [JsonPropertyName("EMPLOYEE_NAME_OTHER")]
        public string? EMPLOYEE_NAME_OTHER { get; set; }

        [JsonPropertyName("EMPLOYEE_STATUS_ID")]
        public string? EMPLOYEE_STATUS_ID { get; set; }

        [JsonPropertyName("ORGANIZATION_ID")]
        public string? ORGANIZATION_ID { get; set; }

        [JsonPropertyName("PR_ORGANIZATION_ID")]
        public string? PR_ORGANIZATION_ID { get; set; }

        [JsonPropertyName("PR_ORGANIZATION_NAME")]
        public string? PR_ORGANIZATION_NAME { get; set; }

        [JsonPropertyName("HR_PARENT_ORGANIZATION_ID")]
        public string? HR_PARENT_ORGANIZATION_ID { get; set; }
    }
}
