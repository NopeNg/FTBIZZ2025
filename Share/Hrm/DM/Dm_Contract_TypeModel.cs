using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Share.Hrm.DM
{
    [Table("DM_CONTRACT_TYPE")]
    public class Dm_Contract_TypeModel
    {
        [Key]
        [JsonPropertyName("CONTRACT_TYPE_ID")]
        public string? CONTRACT_TYPE_ID { get; set; }

        [JsonPropertyName("CONTRACT_TYPE_NAME")]
        public string? CONTRACT_TYPE_NAME { get; set; }

        [JsonPropertyName("CONTRACT_TYPE_NAME_EN")]
        public string? CONTRACT_TYPE_NAME_EN { get; set; }

        [JsonPropertyName("CONTRACT_TYPE_NAME_OTHER")]
        public string? CONTRACT_TYPE_NAME_OTHER { get; set; }

        [JsonPropertyName("AUTO_CONTRACT_NO")]
        public string? AUTO_CONTRACT_NO { get; set; }

        [JsonPropertyName("AUTO_APPENDIX_CONTRACT_NO")]
        public string? AUTO_APPENDIX_CONTRACT_NO { get; set; }

        [JsonPropertyName("AUTO_CONTRACT_NO_BY")]
        public string? AUTO_CONTRACT_NO_BY { get; set; }

        [JsonPropertyName("ORDER_NUMBER")]
        public short? ORDER_NUMBER { get; set; }

        [JsonPropertyName("IS_OFFICIAL")]
        public short? IS_OFFICIAL { get; set; }

        [JsonPropertyName("IS_OUTSOURCE")]
        public short? IS_OUTSOURCE { get; set; }

        [JsonPropertyName("IS_SABBATICAL")]
        public short? IS_SABBATICAL { get; set; }

        [JsonPropertyName("IS_SELF_EVAL")]
        public short? IS_SELF_EVAL { get; set; }

        [JsonPropertyName("CONTRACT_PERIOD")]
        public short? CONTRACT_PERIOD { get; set; }

        [JsonPropertyName("CONTRACT_TYPE_PERIOD")]
        public string? CONTRACT_TYPE_PERIOD { get; set; }

        [JsonPropertyName("CONTRACT_TYPE_NAME_SORT")]
        public string? CONTRACT_TYPE_NAME_SORT { get; set; }

        [JsonPropertyName("DUTY_RATE")]
        public decimal? DUTY_RATE { get; set; }

        [JsonPropertyName("USER_ID")]
        public string? USER_ID { get; set; }

        [JsonPropertyName("ACTIVE")]
        public short? ACTIVE { get; set; }

        [JsonPropertyName("NUM_BEFORE_QUIT")]
        public int? NUM_BEFORE_QUIT { get; set; }

        [JsonPropertyName("NUM_WARNING_DAY")]
        public int? NUM_WARNING_DAY { get; set; }

        [JsonPropertyName("IS_SKIP_WEEKDAY")]
        public short? IS_SKIP_WEEKDAY { get; set; }

        [JsonPropertyName("WEEK_DAYS")]
        public string? WEEK_DAYS { get; set; }
    }

    public class Dm_Contract_TypeViewModel : Dm_Contract_TypeModel
    {
    }
}