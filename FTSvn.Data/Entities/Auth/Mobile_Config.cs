using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FTSvn.Data.Entities.Auth
{
    [Table("MOBI_CONFIG_API_CUSTOMER")]
    public class Mobile_Config
    {
        [Key]
        public string? CUSTOMER_ID { get; set; } 
        public string? PASSWORD { get; set; } 
        public string? CUSTOMER_NAME { get; set; } 
        public string? CUSTOMER_TAX { get; set; } 
        public string? CUSTOMER_URL { get; set; } 
        public string? LIST_MENU_ID { get; set; } 
        public int ACTIVE { get; set; } 
        public string? USER_API { get; set; }
        public string? PASS_API { get; set; }
        public string? IMG_LOGO { get; set; }
        public string? GS_FIREBASE_ANDROID { get; set; }
        public string? GS_FIREBASE_IOS { get; set; }

    }
}
