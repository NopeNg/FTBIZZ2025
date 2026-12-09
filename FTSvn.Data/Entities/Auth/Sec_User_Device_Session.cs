using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FTSvn.Data.Entities.Auth
{
    [Table("SEC_USER_DEVICE_SESSION")]
    public class Sec_User_Device_Session
    {
        [Key] public Guid PR_KEY { get; set; } 
        public string USER_ID { get; set; } = string.Empty; 
        public string DEVICE_ID { get; set; } = string.Empty;
        public string TOTP_SECRET { get; set; } = string.Empty;
        public string FCM_TOKEN { get; set; } = string.Empty;
        public string REFRESH_TOKEN { get; set; } = string.Empty;
        public DateTime? REFRESH_TOKEN_EXPIRY_DATE { get; set; }
        public bool IS_STATE { get; set; } 
        public string IP_ADDRESS { get; set; } = string.Empty;
        public DateTime LAST_LOGIN_DATE { get; set; }
        public DateTime? LAST_ACCESS_DATE { get; set; }
        public DateTime? LAST_LOGOUT_DATE { get; set; }
        public string APP_PIN { get; set; } = string.Empty;
    }

}
