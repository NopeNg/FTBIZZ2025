using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Hrm.DM
{
    [Table("DM_CONTRACT_PROGRESS")]
    public class Dm_Contract_Progress
    {
        [Key]
        public string? CONTRACT_PROGRESS_ID { get; set; }
        public string? CONTRACT_PROGRESS_NAME { get; set; }
        public string? CONTRACT_PROGRESS_NAME_EN { get; set; }
        public string? CONTRACT_PROGRESS_NAME_OTHER { get; set; }
        public short ACTIVE { get; set; }
        public string? USER_ID { get; set; }
        public string? COMMENT_DETAIL { get; set; }
    }
}
