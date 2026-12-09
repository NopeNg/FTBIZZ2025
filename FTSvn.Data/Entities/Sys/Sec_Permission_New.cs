using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FTSvn.Data.Entities.Hrm.Sys
{
    [Table("SEC_PERMISSION_NEW")]
    public class Sec_Permission_New
    {
        [Key]
        public Guid PR_KEY { get; set; }
        public string? FUNCTION_ID { get; set; }
        public string? USER_GROUP_ID { get; set; }
        public string? MODULE_ID { get; set; }
        public string? PER_DESCRIPTION { get; set; }
        public string? COMMENTS { get; set; }
        public Int16 ACTIVE { get; set; }
        public Int16 IS_VIEW { get; set; }
        public Int16 IS_ADDNEW { get; set; }
        public Int16 IS_EDIT { get; set; }
        public Int16 IS_DELETE { get; set; }
        public Int16 IS_EXECUTE { get; set; }
        public string? PERMISSION_TYPE { get; set; }
    }
}