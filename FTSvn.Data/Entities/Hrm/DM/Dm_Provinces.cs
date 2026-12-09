using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FTSvn.Data.Entities.Hrm.DM
{
    [Table("DM_PROVINCES")]
    public class Dm_Provinces
    {
        [Key]
        public string? PROVINCE_ID { get; set; }
        public string? PROVINCE_NAME { get; set; }
        public string? PROVINCE_NAME_EN { get; set; }
        public string? USER_ID { get; set; }
        public short ACTIVE { get; set; }
        public string? REGION_ID { get; set; }
        public string? PROVINCE_TAX_ID { get; set; }
        public string? PROVINCE_INS_ID { get; set; }
        public decimal INDEX_ROW { get; set; }
    }
}
