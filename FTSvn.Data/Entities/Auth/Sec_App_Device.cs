using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FTSvn.Data.Entities.Auth
{
    [Table("SEC_APP_DEVICE")]
    public class Sec_App_Device
    {
        [Key] public string? DEVICE_ID { get; set; } 
        public string? DEVICE_NAME { get; set; } 
        public string? PLATFORM { get; set; } 
        public string? OS_VERSION { get; set; } 
        public string? APP_VERSION { get; set; } 
        public DateTime? CREATED_DATE { get; set; } 

    }
}
