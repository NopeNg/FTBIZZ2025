using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Share.Hrm.Hr
{
    public class Hr_Profile_ExitViewModel
    {
        public string? EMPLOYEE_ID { get; set; }
        public string? MISSION_PURPOSE_ID { get; set; }
        public DateTime? DATE_START { get; set; }
        public DateTime? DATE_END { get; set; }
        public string? CONTENTS { get; set; }

    }

    [Table("HR_PROFILE_EXIT")]
    public class Hr_Profile_Exit_View
    {
        [Key]
        [JsonPropertyName("PR_KEY")]
        public Guid? PR_KEY { get; set; }

        [JsonPropertyName("EMPLOYEE_ID")]
        public string? EMPLOYEE_ID { get; set; }

        [JsonPropertyName("DATE_START")]
        public DateTime? DATE_START { get; set; }

        [JsonPropertyName("NO_MONTHS")]
        public int? NO_MONTHS { get; set; }

        [JsonPropertyName("DATE_END")]
        public DateTime? DATE_END { get; set; }

        [JsonPropertyName("CONTENTS")]
        public string? CONTENTS { get; set; }

        [JsonPropertyName("PROFILE_EXIT_PLACE_ID")]
        public string? PROFILE_EXIT_PLACE_ID { get; set; }

        [JsonPropertyName("PROFILE_EXIT_PLACE_TEXT")]
        public string? PROFILE_EXIT_PLACE_TEXT { get; set; }

        [JsonPropertyName("EXPENSE_REGISTRY")]
        public decimal? EXPENSE_REGISTRY { get; set; }

        [JsonPropertyName("EXPENSE_OUT")]
        public decimal? EXPENSE_OUT { get; set; }

        [JsonPropertyName("CONTENTS1")]
        public string? CONTENTS1 { get; set; }

        [JsonPropertyName("ACTIVE")]
        public short? ACTIVE { get; set; }

        [JsonPropertyName("USER_ID")]
        public string? USER_ID { get; set; }

        [JsonPropertyName("MISSION_ID")]
        public string? MISSION_ID { get; set; }

        [JsonPropertyName("MISSION_PURPOSE_ID")]
        public string? MISSION_PURPOSE_ID { get; set; }

        [JsonPropertyName("IS_FOREIGN")]
        public short? IS_FOREIGN { get; set; }

        [JsonPropertyName("MISSION_PURPOSE_TEXT")]
        public string? MISSION_PURPOSE_TEXT { get; set; }

        [JsonPropertyName("EXPENSE_OUT_1")]
        public decimal? EXPENSE_OUT_1 { get; set; }

        [JsonPropertyName("DATE_BORROW_PASSPORT")]
        public DateTime? DATE_BORROW_PASSPORT { get; set; }

        [JsonPropertyName("DATE_PAY_PASSPORT")]
        public DateTime? DATE_PAY_PASSPORT { get; set; }

        [JsonPropertyName("TYPE_PASSPORT")]
        public string? TYPE_PASSPORT { get; set; }

        [JsonPropertyName("DATE_SUBMIT_REPORT")]
        public DateTime? DATE_SUBMIT_REPORT { get; set; }

        [JsonPropertyName("IS_EXPENSE_REGISTRY")]
        public short? IS_EXPENSE_REGISTRY { get; set; }

        [JsonPropertyName("IS_EXPENSE_OUT")]
        public short? IS_EXPENSE_OUT { get; set; }

        [JsonPropertyName("IS_EXPENSE_OUT_1")]
        public short? IS_EXPENSE_OUT_1 { get; set; }

        //Các trường bổ sung từ lệnh join với bảng DM_HR_MISSION
        [JsonPropertyName("ATTACH")]
        public string? ATTACH { get; set; }

        [JsonPropertyName("MISSION_NO")]
        public string? MISSION_NO { get; set; }

        [JsonPropertyName("MISSION_NAME")]
        public string? MISSION_NAME { get; set; }
    }
}
