using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Share.Incosaf
{
    public class Hr_Project_JobModel
    {
        // --- Các trường gốc từ HR_PROJECT_JOB ---
        [Key][JsonRequired]
        //[Required(ErrorMessage = "Mã công việc (JOB_ID) không được thiếu!")]
        [JsonPropertyName("JOB_ID")]
        public string JOB_ID { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("JOB_NAME")]
        public string JOB_NAME { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("EMPLOYEE_ID")]
        public string EMPLOYEE_ID { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("JOB_DATE_CREATE")]
        public DateTime JOB_DATE_CREATE { get; set; } = DateTime.Now;

        [JsonRequired][JsonPropertyName("JOB_DATE_MODIFIED")]
        public DateTime JOB_DATE_MODIFIED { get; set; } = DateTime.Now;

        [JsonRequired][JsonPropertyName("JOB_TRAN_ID")]
        public string JOB_TRAN_ID { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("JOB_TRAN_STATUS_ID")]
        public string JOB_TRAN_STATUS_ID { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("EMPLOYEE_ID_CHECK")]
        public string EMPLOYEE_ID_CHECK { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("EMPLOYEE_ID_APPROVED")]
        public string EMPLOYEE_ID_APPROVED { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("PR_ORGANIZATION_ID")]
        public string PR_ORGANIZATION_ID { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("ORGANIZATION_ID")]
        public string ORGANIZATION_ID { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("JOB_DAY_START_PLAN")]
        public DateTime JOB_DAY_START_PLAN { get; set; } = DateTime.Now;

        [JsonRequired][JsonPropertyName("JOB_DAY_END_PLAN")]
        public DateTime JOB_DAY_END_PLAN { get; set; } = DateTime.Now;

        [JsonRequired][JsonPropertyName("JOB_CONTENT")]
        public string JOB_CONTENT { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("JOB_ADDRESS")]
        public string JOB_ADDRESS { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("PROVINCE_ID")]
        public string PROVINCE_ID { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("DISTRICT_ID")]
        public string DISTRICT_ID { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("COMMUNES_ID")]
        public string COMMUNES_ID { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("LIST_EMPLOYEE_ID_JOIN")]
        public string LIST_EMPLOYEE_ID_JOIN { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("CUS_ID")]
        public string CUS_ID { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("CUS_NAME")]
        public string CUS_NAME { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("CONTRACT_NO")]
        public string CONTRACT_NO { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("CONTRACT_DATE")]
        public DateTime? CONTRACT_DATE { get; set; }

        [JsonRequired][JsonPropertyName("CONTRACT_NAME")]
        public string CONTRACT_NAME { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("CONTRACT_VALUE")]
        public decimal? CONTRACT_VALUE { get; set; }

        [JsonRequired][JsonPropertyName("TIME_CHECK_IN")]
        public DateTime TIME_CHECK_IN { get; set; } = DateTime.Now;

        [JsonRequired][JsonPropertyName("TIME_CHECK_OUT")]
        public DateTime TIME_CHECK_OUT { get; set; } = DateTime.Now;

        [JsonRequired][JsonPropertyName("ADRRESS_MAP_CHECKIN")]
        public string ADRRESS_MAP_CHECKIN { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("ADRRESS_MAP_CHECKOUT")]
        public string ADRRESS_MAP_CHECKOUT { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("IMG_CHECKIN")]
        public string IMG_CHECKIN { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("IMG_CHECKOUT")]
        public string IMG_CHECKOUT { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("JOB_DAY_START")]
        public DateTime JOB_DAY_START { get; set; } = DateTime.Now;

        [JsonRequired][JsonPropertyName("JOB_DAY_END")]
        public DateTime JOB_DAY_END { get; set; } = DateTime.Now;

        [JsonRequired][JsonPropertyName("JOB_RESULT")]
        public string JOB_RESULT { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("JOB_IS_SUCCESS")]
        public bool JOB_IS_SUCCESS { get; set; }

        [JsonRequired][JsonPropertyName("JOB_NOT_SUCCESS")]
        public string JOB_NOT_SUCCESS { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("JOB_PROGRESS")]
        public string JOB_PROGRESS { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("EMPLOYEE_ID_HEAD")]
        public string EMPLOYEE_ID_HEAD { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("STATUS_CONTRACT")]
        public string STATUS_CONTRACT { get; set; } = string.Empty;

        [JsonRequired][JsonPropertyName("ADDRESS_VERSION_ID")]
        public string ADDRESS_VERSION_ID { get; set; } = string.Empty;


        // --- Các trường JOIN & Computed Columns ---
        [JsonPropertyName("EMPLOYEE_NAME")]
        public string EMPLOYEE_NAME { get; set; } = string.Empty;        // Từ HR_EMPLOYEE_INFO (F0)

        [JsonPropertyName("PROVINCE_NAME")]
        public string PROVINCE_NAME { get; set; } = string.Empty;        // Từ DM_PROVINCES

        [JsonPropertyName("PR_ORGANIZATION_NAME")]
        public string PR_ORGANIZATION_NAME { get; set; } = string.Empty; // Từ DM_PR_HR_ORGANIZATION

        [JsonPropertyName("LIST_ASSET_ID")]
        public string LIST_ASSET_ID { get; set; } = string.Empty;         // Ghép từ AS_ASSET_RQ_DETAIL

        [JsonPropertyName("FILE_COUNT")]
        public int FILE_COUNT { get; set; }                               // Đếm từ JOB_TRAN_FILE_ATTACH

        [JsonPropertyName("IS_VIEW_DETAIL")]
        public int IS_VIEW_DETAIL { get; set; }

        [JsonPropertyName("DISTRICT_NAME")]
        public string DISTRICT_NAME { get; set; } = string.Empty;

        [JsonPropertyName("COMMUNES_NAME")]
        public string COMMUNES_NAME { get; set; } = string.Empty;

        [JsonPropertyName("LIST_EMPLOYEE_ID_CHECK")]
        public string LIST_EMPLOYEE_ID_CHECK { get; set; } = string.Empty;

        [JsonPropertyName("LIST_EMPLOYEE_ID_APPROVED")]
        public string LIST_EMPLOYEE_ID_APPROVED { get; set; } = string.Empty;

    }
}
