using Share.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Log
{
    [Table("LOGGING")]
    public class Logging
    {
        [Key]
        public decimal PR_KEY { get; set; }
        public string USER_ID { get; set; } = string.Empty;
        public string ACTION_TYPE { get; set; } = string.Empty;
        public DateTime ACTION_DATETIME { get; set; } = DateTime.Now;
        public string DESCRIPTION { get; set; } = string.Empty;
    }
}
