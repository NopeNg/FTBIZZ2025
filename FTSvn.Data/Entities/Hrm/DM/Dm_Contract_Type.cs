using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace FTSvn.Data.Entities.Hrm.DM
{
    [Table("DM_CONTRACT_TYPE")]
    public class Dm_Contract_Type
    {
        [Key]
        [Column("CONTRACT_TYPE_ID")]
        public string? CONTRACT_TYPE_ID { get; set; }

        [Column("CONTRACT_TYPE_NAME")]
        public string? CONTRACT_TYPE_NAME { get; set; }

        [Column("CONTRACT_TYPE_NAME_EN")]
        public string? CONTRACT_TYPE_NAME_EN { get; set; }

        [Column("CONTRACT_TYPE_NAME_OTHER")]
        public string? CONTRACT_TYPE_NAME_OTHER { get; set; }

        [Column("AUTO_CONTRACT_NO")]
        public string? AUTO_CONTRACT_NO { get; set; }

        [Column("AUTO_APPENDIX_CONTRACT_NO")]
        public string? AUTO_APPENDIX_CONTRACT_NO { get; set; }

        [Column("AUTO_CONTRACT_NO_BY")]
        public string? AUTO_CONTRACT_NO_BY { get; set; }

        [Column("ORDER_NUMBER")]
        public short? ORDER_NUMBER { get; set; }

        [Column("IS_OFFICIAL")]
        public short? IS_OFFICIAL { get; set; }

        [Column("IS_OUTSOURCE")]
        public short? IS_OUTSOURCE { get; set; }

        [Column("IS_SABBATICAL")]
        public short? IS_SABBATICAL { get; set; }

        [Column("IS_SELF_EVAL")]
        public short? IS_SELF_EVAL { get; set; }

        [Column("CONTRACT_PERIOD")]
        public short? CONTRACT_PERIOD { get; set; }

        [Column("CONTRACT_TYPE_PERIOD")]
        public string? CONTRACT_TYPE_PERIOD { get; set; }

        [Column("CONTRACT_TYPE_NAME_SORT")]
        public string? CONTRACT_TYPE_NAME_SORT { get; set; }

        [Column("DUTY_RATE")]
        public decimal? DUTY_RATE { get; set; }

        [Column("USER_ID")]
        public string? USER_ID { get; set; }

        [Column("ACTIVE")]
        public short? ACTIVE { get; set; }

        [Column("NUM_BEFORE_QUIT")]
        public int? NUM_BEFORE_QUIT { get; set; }

        [Column("NUM_WARNING_DAY")]
        public int? NUM_WARNING_DAY { get; set; }

        [Column("IS_SKIP_WEEKDAY")]
        public short? IS_SKIP_WEEKDAY { get; set; }

        [Column("WEEK_DAYS")]
        public string? WEEK_DAYS { get; set; }
    }
}
