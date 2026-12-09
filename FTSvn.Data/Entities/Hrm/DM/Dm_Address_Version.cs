using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Hrm.DM
{
    [Table("DM_ADDRESS_VERSION")]
    public class Dm_Address_Version
    {
        [Key]
        [Column("VERSION_ID", TypeName = "nvarchar(20)")]
        public string VERSION_ID { get; set; } = string.Empty;

        [Column("VERSION_NAME", TypeName = "nvarchar(200)")]
        public string VERSION_NAME { get; set; } = string.Empty;

        [Column("DESCRIPTION", TypeName = "nvarchar(200)")]
        public string? DESCRIPTION { get; set; }

        [Column("LIST_ORDER", TypeName = "money")]
        public decimal LIST_ORDER { get; set; }

        [Column("ACTIVE", TypeName = "bit")]
        public bool ACTIVE { get; set; } = true;
    }
}
