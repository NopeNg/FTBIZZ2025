using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Mobile
{
    [Table("SEC_PERMISSION_NEW")]
    public class SEC_PERMISSION_NEW
    {
        [Key]
        public string? PR_KEY { get; set; }
        public string? FUNCTION_ID { get; set; }
        public string? USER_GROUP_ID { get; set; }  
        public string? MODULE_ID { get; set; }
        public string? PER_DESCRIPTION { get; set; }
        public string? COMMENTS { get; set; }
        public string? ACTIVE { get; set; }
        public string? IS_VIEW { get; set; }
        public string? IS_ADDNEW { get; set; }
        public string? IS_EDIT { get; set; }
        public string? IS_DELETE { get; set; }
        public string? IS_EXECUTE { get; set; }
        public string? PERMISSION_TYPE { get; set; }

    }
}
