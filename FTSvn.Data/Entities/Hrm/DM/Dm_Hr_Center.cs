using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FTSvn.Data.Entities.Hrm.DM
{
    [Table("DM_HR_CENTER")]
    public class Dm_Hr_Center
    {
        [Key]
        public string? HR_CENTER_ID { get; set; }
        public string? HR_CENTER_NAME { get; set; }
        public string? HR_CENTER_ADDRESS { get; set; }
        public string? PHONE { get; set; }
        public string? EMAIL { get; set; }
        public string? USER_ID { get; set; }
        public short ACTIVE { get; set; }
    }
}
