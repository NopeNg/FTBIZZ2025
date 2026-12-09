using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Sys
{
    [Table("SYS_CACHE_TRACKER")]
    public class Sys_Cache_Tracker
    {
        [Key] public string ID { get; set; } = string.Empty;
        public DateTime LAST { get; set; }
    }
}
