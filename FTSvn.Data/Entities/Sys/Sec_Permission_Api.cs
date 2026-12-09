using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Sys
{
    [Table("SEC_PERMISSION_API")]
    public class Sec_Permission_Api
    {
        [Key]
        public Guid PR_KEY { get; set; }
        public string USER_GROUP_ID { get; set; } = string.Empty;
        public string FUNCTION_ID { get; set; } = string.Empty;
        public string PERMISSION_TYPE { get; set; } = string.Empty;
        public string DESCRIPTION { get; set; } = string.Empty;
        public bool ACTIVE { get; set; }
        
    }
}
