using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FTSvn.Data.Entities.Sys
{
    [Table("SYS_APP_CONFIG")]
    public class Sys_App_Config
    {
        [Key]
        public string APP_ID { get; set; } = string.Empty;
        public string? APP_NAME { get; set; }
        public string? CONFIG { get; set; }
        public string? CONFIG_COLUMN { get; set; }
        public string? USER_ID { get; set; }
    }
}
