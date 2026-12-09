using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Hrm.PR
{
    public class PrEmSalaryNewModel
    {

    }
    public class PayslipModel
    {
        [JsonPropertyName("PR_KEY")]
        public Guid PR_KEY { get; set; } 

        [JsonPropertyName("EMPLOYEE_ID")]
        public string EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("DAY_START")]
        public DateTime DAY_START { get; set; }
        [JsonPropertyName("DAY_END")]
        public DateTime DAY_END { get; set; }
        [JsonPropertyName("TIMEKEEPING_TYPE")]
        public string TIMEKEEPING_TYPE { get; set; } = string.Empty;

        /* Cột Join */
        [JsonPropertyName("EMPLOYEE_NAME")]
        public string EMPLOYEE_NAME { get; set; } = string.Empty;
        [JsonPropertyName("TIMEKEEPING_TYPE_ID")]
        public string TIMEKEEPING_TYPE_ID { get; set; } = string.Empty;
        [JsonPropertyName("TIMEKEEPING_TYPE_NAME")]
        public string TIMEKEEPING_TYPE_NAME { get; set; } = string.Empty;
        [JsonPropertyName("IS_VIEW_LOCK")]
        public short IS_VIEW_LOCK { get; set; }

        /* Cột Ảo */
        [JsonPropertyName("YEAR_VIEW")]
        public int YEAR_VIEW { get; set; }
        [JsonPropertyName("MONTH_VIEW")]
        public int MONTH_VIEW { get; set; }
        [JsonPropertyName("FILE_NAME")]
        public string FILE_NAME { get; set; } = string.Empty;
        [JsonPropertyName("FILE_PATH")][JsonIgnore] /* Bỏ qua FILE_PATH không đẩy lên cho client xem */
        public string FILE_PATH { get; set; } = string.Empty;
        [JsonPropertyName("FILE_EXISTS")]
        public bool FILE_EXISTS { get; set; }

    }
}
