using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Sys
{
    public class Sys_CacheTrackerModel
    {
        [Key] public string ID { get; set; } = string.Empty;
        public DateTime LAST { get; set; }
    }

    public class TrackerReload
    {
        public string ID { get; set; } = string.Empty;
        public DateTime LAST { get; set; }
    }
}
