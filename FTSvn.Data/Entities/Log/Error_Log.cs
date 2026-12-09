using Share.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Log
{
    [Table("ERROR_LOG")]
    public class Error_Log
    {
        [Key]
        public Guid PR_KEY { get; set; } = Guid.CreateVersion7();
        public string ERROR_ID { get; set; } = string.Empty;
        public DateTime ERROR_DATE { get; set; } = DateTime.Now;
        public string ERROR_TRAN { get; set; } = string.Empty;
        public string ERROR_MESSAGE { get; set; } = string.Empty;
        public string USER_ID { get; set; } = UserContext.userId;

    }
}
