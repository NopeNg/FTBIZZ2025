using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Sys
{
    [Table("SYS_TRANSLATE")]
    public class Sys_Translate
    {
        [Key] public string RES_ID { get; set; } = string.Empty;
        public string FORM_ID { get; set; } = string.Empty;
        public string VALUE_ID { get; set; } = string.Empty;
        public string VN { get; set; } = string.Empty;
        public string CN { get; set; } = string.Empty;
        public string EN { get; set; } = string.Empty;
        public string JP { get; set; } = string.Empty;
        public string KR { get; set; } = string.Empty;
        public string LAOS { get; set; } = string.Empty;

    }
}
