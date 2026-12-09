using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FTSvn.Data.Entities.Hrm.DM
{
    [Table("DM_DISTRICTS")]
    public class Dm_Districts
    {
        [Key]
        public string? DISTRICT_ID { get; set; }
        public string? DISTRICT_NAME { get; set; }
        public string? DISTRICT_NAME_EN { get; set; }
        public string? USER_ID { get; set; }
        public short ACTIVE { get; set; }
        public string? PROVINCE_ID { get; set; }
        public string? DISTRICT_TAX_ID { get; set; }
        public string? DISTRICT_INS_ID { get; set; }
        public decimal INDEX_ROW { get; set; }
    }
}
