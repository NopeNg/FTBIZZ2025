using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FTSvn.Data.Entities
{
    [Table("MOBILE_MENU_GROUP")]
    public class MobileMenuGroup
    {
        [Key]
        public string? GROUP_ID { get; set; }
        public string? GROUP_TITLE { get; set; }
    }
}
