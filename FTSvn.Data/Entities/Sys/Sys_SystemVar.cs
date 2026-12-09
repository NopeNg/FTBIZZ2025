using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Sys
{
    [Table("SYS_SYSTEMVAR")]
    public class Sys_SystemVar
    {
        [Key] public string VAR_NAME { get; set; } = string.Empty;
        public string VAR_VALUE { get; set; } = string.Empty;
        public string DESCRIPTION { get; set; } = string.Empty;
        public string VAR_TYPE { get; set; } = string.Empty;
        public string VAR_GROUP { get; set; } = string.Empty;
    }
}
