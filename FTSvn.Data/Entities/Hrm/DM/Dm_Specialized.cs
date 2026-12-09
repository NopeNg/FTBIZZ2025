using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FTSvn.Data.Entities.Hrm.DM
{
    [Table("DM_SPECIALIZED")]

    public class Dm_Specialized
    {
        [Key]
        public string? SPECIALIZED_ID { get; set; }
        public string? SPECIALIZED_NAME { get; set; }
        public string? USER_ID { get; set; }
        public short ACTIVE { get; set; }
        public string? SPECIALIZED_NAME_ORTHER { get; set; }
        public string? GROUP_SPECIALIZED_ID { get; set; }
    }
}
