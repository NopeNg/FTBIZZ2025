using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Hrm.DM
{
    [Table("DM_COMMUNES_NEW")]
    public class Dm_Communes_New
    {
        [Key]
        public string? COMMUNES_ID { get; set; }
        public string? COMMUNES_NAME { get; set; }
        public string? COMMUNES_NAME_EG { get; set; }
        public string? USER_ID { get; set; }
        public short ACTIVE { get; set; }
        public string? PROVINCE_ID { get; set; }
        public string? COMMUNES_TAX_ID { get; set; }
        public string? COMMUNES_INS_ID { get; set; }
        public decimal INDEX_ROW { get; set; }
    }
}
