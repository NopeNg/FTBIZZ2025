using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Hrm.DM
{
    [Table("DM_NATIONALITY")]

    public class Dm_Nationality
    {
        [Key]
        public string? NATIONALITY_ID { get; set; }
        public string? NATIONALITY_NAME { get; set; }
        public short ACTIVE { get; set; }
        public string? USER_ID { get; set; }
        public string? NATIONALITY_NAME_OTHER { get; set; }
        public string? ALPHA_CODE { get; set; }
        public string? NUMERIC_CODE { get; set; }
        public string? SOVEREIGNTY { get; set; }
        public string? INTERNET_TLD { get; set; }
        public short IS_IMPORTANT { get; set; }
    }
}
