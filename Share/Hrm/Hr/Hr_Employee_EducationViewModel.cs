using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Share.Hrm.Hr
{
    [Table("HR_EMPLOYEE_EDUCATION")]
    public class Hr_Employee_EducationModel
    {
        // Các trường bảng HR_EMPLOYEE_EDUCATION
        [Key]
        [JsonPropertyName("PR_KEY")] public Guid PR_KEY { get; set; }
        [JsonPropertyName("EMPLOYEE_ID")] public string EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("EDUCATION_ID")] public string EDUCATION_ID { get; set; } = string.Empty;
        [JsonPropertyName("SCHOOL_NAME")] public string SCHOOL_NAME { get; set; } = string.Empty;
        [JsonPropertyName("DEPARTMENT_NAME")] public string DEPARTMENT_NAME { get; set; } = string.Empty;
        [JsonPropertyName("SPECIALIZATION")] public string SPECIALIZATION { get; set; } = string.Empty;
        [JsonPropertyName("SPECIALIZATION_ID")] public string SPECIALIZATION_ID { get; set; } = string.Empty;
        [JsonPropertyName("YEAR_START")] public string YEAR_START { get; set; } = string.Empty;
        [JsonPropertyName("YEAR_END")] public string YEAR_END { get; set; } = string.Empty;
        [JsonPropertyName("RESULTS")] public string RESULTS { get; set; } = string.Empty;
        [JsonPropertyName("EDUCATION_RESULTS_ID")] public string EDUCATION_RESULTS_ID { get; set; } = string.Empty;
        [JsonPropertyName("COMMENTS")] public string COMMENTS { get; set; } = string.Empty;
        [JsonPropertyName("START_DATE")] public DateTime? START_DATE { get; set; }
        [JsonPropertyName("END_DATE")] public DateTime? END_DATE { get; set; }
        [JsonPropertyName("EDUCATION_TYPE")] public string EDUCATION_TYPE { get; set; } = string.Empty;
        [JsonPropertyName("EDUCATION_STATUS")] public string EDUCATION_STATUS { get; set; } = string.Empty;
        [JsonPropertyName("EDU_HAND_IN_DATE")] public DateTime? EDU_HAND_IN_DATE { get; set; }
        [JsonPropertyName("EDU_HAND_IN_RC_NO")] public string EDU_HAND_IN_RC_NO { get; set; } = string.Empty;
        [JsonPropertyName("EDU_PAY_DATE")] public DateTime? EDU_PAY_DATE { get; set; }
        [JsonPropertyName("EDU_PAY_RC_NO")] public string EDU_PAY_RC_NO { get; set; } = string.Empty;
        [JsonPropertyName("RANK")] public int? RANK { get; set; }
        [JsonPropertyName("HR_TRANING_FORM_ID")] public string HR_TRANING_FORM_ID { get; set; } = string.Empty;
        [JsonPropertyName("HR_UNIVERSITY_ID")] public string HR_UNIVERSITY_ID { get; set; } = string.Empty;
        [JsonPropertyName("NATIONALITY_ID")] public string NATIONALITY_ID { get; set; } = string.Empty;
        [JsonPropertyName("EDU_MAX")] public short? EDU_MAX { get; set; }
        [JsonPropertyName("COMMENT_EX1")] public string COMMENT_EX1 { get; set; } = string.Empty;
        [JsonPropertyName("COMMENT_EX2")] public string COMMENT_EX2 { get; set; } = string.Empty;
        [JsonPropertyName("COMMENT_EX3")] public string COMMENT_EX3 { get; set; } = string.Empty;
        [JsonPropertyName("ATTACH")] public string ATTACH { get; set; } = string.Empty;

        // Các trường JOIN từ HR_EMPLOYEE_INFO & DM_PR_HR_ORGANIZATION
        [JsonPropertyName("EMPLOYEE_NAME")] public string EMPLOYEE_NAME { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_NAME_OTHER")] public string EMPLOYEE_NAME_OTHER { get; set; } = string.Empty;
        [JsonPropertyName("EMPLOYEE_STATUS_ID")] public string EMPLOYEE_STATUS_ID { get; set; } = string.Empty;
        [JsonPropertyName("ORGANIZATION_ID")] public string ORGANIZATION_ID { get; set; } = string.Empty;
        [JsonPropertyName("PR_ORGANIZATION_ID")] public string PR_ORGANIZATION_ID { get; set; } = string.Empty;
        [JsonPropertyName("PR_ORGANIZATION_NAME")] public string PR_ORGANIZATION_NAME { get; set; } = string.Empty;
        [JsonPropertyName("HR_PARENT_ORGANIZATION_ID")] public string HR_PARENT_ORGANIZATION_ID { get; set; } = string.Empty;

        // Các trường JOIN từ các bảng Danh mục (DM)
        [JsonPropertyName("EDUCATION_NAME")] public string EDUCATION_NAME { get; set; } = string.Empty;
        [JsonPropertyName("SPECIALIZED_NAME")] public string SPECIALIZED_NAME { get; set; } = string.Empty;
        [JsonPropertyName("EDUCATION_TYPE_NAME")] public string EDUCATION_TYPE_NAME { get; set; } = string.Empty;
        [JsonPropertyName("EDUCATION_STATUS_NAME")] public string EDUCATION_STATUS_NAME { get; set; } = string.Empty;
        [JsonPropertyName("EDUCATION_RESULTS_NAME")] public string EDUCATION_RESULTS_NAME { get; set; } = string.Empty;
        [JsonPropertyName("HR_TRANING_FORM_NAME")] public string HR_TRANING_FORM_NAME { get; set; } = string.Empty;
        [JsonPropertyName("HR_UNIVERSITY_NAME")] public string HR_UNIVERSITY_NAME { get; set; } = string.Empty;
        [JsonPropertyName("NATIONALITY_NAME")] public string NATIONALITY_NAME { get; set; } = string.Empty;
        [JsonPropertyName("EDUCATION_LEVEL_GROUP_ID")] public string EDUCATION_LEVEL_GROUP_ID { get; set; } = string.Empty;
        [JsonPropertyName("SPECIALIZED_NAME_ORTHER")] public string SPECIALIZED_NAME_ORTHER { get; set; } = string.Empty;
        [JsonPropertyName("HR_UNIVERSITY_NAME_ORTHER")] public string HR_UNIVERSITY_NAME_ORTHER { get; set; } = string.Empty;
    }

    public class Hr_Employee_EducationViewModel : Hr_Employee_EducationModel
    {
    }
}
