using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FTSvn.Data.Entities.Auth
{
    [Table("PASSWORD_HISTORY")]
    public class Sys_Password_History
    {
        [Key] public Guid PR_KEY { get; set; }
        public string? USER_ID { get; set; }
        public string? PASSWORD_HASH { get; set; }
        public DateTime CREATED_DATE { get; set; }
    }
}
