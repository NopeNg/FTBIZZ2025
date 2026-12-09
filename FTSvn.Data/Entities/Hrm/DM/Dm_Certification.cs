using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FTSvn.Data.Entities.Hrm.DM
{
    [Table("DM_CERTIFICATION")]
    public class Dm_Certification
    {
        [Key]
        public string? CERTIFICATION_ID { get; set; }
        public string? CERTIFICATION_NAME { get; set; }
        public short ACTIVE { get; set; }
        public string? USER_ID { get; set; }
        public string? HR_CERTIFICATION_GROUP_ID { get; set; }
        public string? CERTIFICA_SHORT_NAME { get; set; }
        public int TIME_LIMIT { get; set; }
        public string? SPECIALIZED_ID { get; set; }
    }
}
