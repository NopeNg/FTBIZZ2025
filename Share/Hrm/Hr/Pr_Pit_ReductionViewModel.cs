using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Share.Hrm.Hr
{
    [Table("PR_PIT_REDUCTION")]
    public class Pr_Pit_ReductionModel
    {
        // Các trường bảng PR_PIT_REDUCTION
        [Key]
        [JsonPropertyName("PR_KEY")] public Guid PR_KEY { get; set; }
        [JsonPropertyName("FR_KEY_CONTACT")] public Guid? FR_KEY_CONTACT { get; set; }
        [JsonPropertyName("EMPLOYEE_ID")] public string EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("CONTACT_NAME")] public string CONTACT_NAME { get; set; } = string.Empty;
        [JsonPropertyName("CONTACT_SEX")] public string CONTACT_SEX { get; set; } = string.Empty;
        [JsonPropertyName("CONTACT_DOB")] public DateTime? CONTACT_DOB { get; set; }
        [JsonPropertyName("YEAR_BIRTH")] public int? YEAR_BIRTH { get; set; }
        [JsonPropertyName("RELATIONSHIP_ID")] public string RELATIONSHIP_ID { get; set; } = string.Empty;
        [JsonPropertyName("PERSONAL_DOC_TYPE_ID")] public string PERSONAL_DOC_TYPE_ID { get; set; } = string.Empty;
        [JsonPropertyName("PIT_IDENTITY_NO")] public string PIT_IDENTITY_NO { get; set; } = string.Empty;
        [JsonPropertyName("PIT_IDENTITY_ISSUE_PLACE")] public string PIT_IDENTITY_ISSUE_PLACE { get; set; } = string.Empty;
        [JsonPropertyName("PIT_IDENTITY_ISSUE_DATE")] public DateTime? PIT_IDENTITY_ISSUE_DATE { get; set; }
        [JsonPropertyName("PIT_PERSONAL_TAXCODE")] public string PIT_PERSONAL_TAXCODE { get; set; } = string.Empty;
        [JsonPropertyName("PIT_PERSONAL_TAXCODE_PLACE")] public string PIT_PERSONAL_TAXCODE_PLACE { get; set; } = string.Empty;
        [JsonPropertyName("PIT_PERSONAL_TAXCODE_DATE")] public DateTime? PIT_PERSONAL_TAXCODE_DATE { get; set; }
        [JsonPropertyName("PIT_NATIONALITY_ID")] public string PIT_NATIONALITY_ID { get; set; } = string.Empty;
        [JsonPropertyName("IS_BACK")] public int? IS_BACK { get; set; }
        [JsonPropertyName("START_DATE_BACK")] public DateTime? START_DATE_BACK { get; set; }
        [JsonPropertyName("IS_REDUCTION")] public int? IS_REDUCTION { get; set; }
        [JsonPropertyName("REDUCTION_DATE")] public DateTime? REDUCTION_DATE { get; set; }
        [JsonPropertyName("DAY_START")] public DateTime? DAY_START { get; set; }
        [JsonPropertyName("DAY_END")] public DateTime? DAY_END { get; set; }
        [JsonPropertyName("BC_NO")] public string BC_NO { get; set; } = string.Empty;
        [JsonPropertyName("BC_BOOK_NO")] public string BC_BOOK_NO { get; set; } = string.Empty;
        [JsonPropertyName("BC_BOOK_NATIONAL")] public string BC_BOOK_NATIONAL { get; set; } = string.Empty;
        [JsonPropertyName("BC_BOOK_PROVINCES")] public string BC_BOOK_PROVINCES { get; set; } = string.Empty;
        [JsonPropertyName("BC_BOOK_DISTRICT")] public string BC_BOOK_DISTRICT { get; set; } = string.Empty;
        [JsonPropertyName("BC_BOOK_COMMUNES")] public string BC_BOOK_COMMUNES { get; set; } = string.Empty;
        [JsonPropertyName("BC_BOOK_PROVINCE_ID")] public string BC_BOOK_PROVINCE_ID { get; set; } = string.Empty;
        [JsonPropertyName("BC_BOOK_DISTRICT_ID")] public string BC_BOOK_DISTRICT_ID { get; set; } = string.Empty;
        [JsonPropertyName("BC_BOOK_COMMUNES_ID")] public string BC_BOOK_COMMUNES_ID { get; set; } = string.Empty;
        [JsonPropertyName("COMMENTS")] public string COMMENTS { get; set; } = string.Empty;
        [JsonPropertyName("PIT_NUM_A1")] public decimal? PIT_NUM_A1 { get; set; }
        [JsonPropertyName("PIT_NUM_A2")] public decimal? PIT_NUM_A2 { get; set; }
        [JsonPropertyName("PIT_NUM_A3")] public decimal? PIT_NUM_A3 { get; set; }
        [JsonPropertyName("PIT_NUM_A4")] public decimal? PIT_NUM_A4 { get; set; }
        [JsonPropertyName("PIT_NUM_A5")] public decimal? PIT_NUM_A5 { get; set; }
        [JsonPropertyName("PIT_TX_A1")] public string PIT_TX_A1 { get; set; } = string.Empty;
        [JsonPropertyName("PIT_TX_A2")] public string PIT_TX_A2 { get; set; } = string.Empty;
        [JsonPropertyName("PIT_TX_A3")] public string PIT_TX_A3 { get; set; } = string.Empty;
        [JsonPropertyName("PIT_TX_A4")] public string PIT_TX_A4 { get; set; } = string.Empty;
        [JsonPropertyName("PIT_TX_A5")] public string PIT_TX_A5 { get; set; } = string.Empty;
        [JsonPropertyName("PIT_DT_A1")] public DateTime? PIT_DT_A1 { get; set; }
        [JsonPropertyName("PIT_DT_A2")] public DateTime? PIT_DT_A2 { get; set; }
        [JsonPropertyName("PIT_DT_A3")] public DateTime? PIT_DT_A3 { get; set; }
        [JsonPropertyName("PIT_DT_A4")] public DateTime? PIT_DT_A4 { get; set; }
        [JsonPropertyName("PIT_DT_A5")] public DateTime? PIT_DT_A5 { get; set; }

        // Các trường JOIN từ HR_EMPLOYEE_INFO, HR_EMPLOYEE_POSITION, HR_EMPLOYEE_STATUS & DM_PR_HR_ORGANIZATION
        [JsonPropertyName("EMPLOYEE_NAME")] public string EMPLOYEE_NAME { get; set; } = string.Empty;
        [JsonPropertyName("PERSONAL_TAXCODE")] public string PERSONAL_TAXCODE { get; set; } = string.Empty;
        [JsonPropertyName("IDENTITY_NO")] public string IDENTITY_NO { get; set; } = string.Empty;
        [JsonPropertyName("PR_ORGANIZATION_ID")] public string PR_ORGANIZATION_ID { get; set; } = string.Empty;
        [JsonPropertyName("PR_ORGANIZATION_NAME")] public string PR_ORGANIZATION_NAME { get; set; } = string.Empty;
        [JsonPropertyName("HR_PARENT_ORGANIZATION_ID")] public string HR_PARENT_ORGANIZATION_ID { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_STATUS_ID")] public string EMPLOYEE_STATUS_ID { get; set; } = string.Empty;

        // Các trường JOIN từ các bảng Danh mục (DM)
        [JsonPropertyName("RELATIONSHIP_NAME")] public string RELATIONSHIP_NAME { get; set; } = string.Empty;
        [JsonPropertyName("PERSONAL_DOC_TYPE_NAME")] public string PERSONAL_DOC_TYPE_NAME { get; set; } = string.Empty;
        [JsonPropertyName("NATIONALITY_NAME")] public string NATIONALITY_NAME { get; set; } = string.Empty;
    }

    public class Pr_Pit_ReductionViewModel : Pr_Pit_ReductionModel
    {
    }
}
