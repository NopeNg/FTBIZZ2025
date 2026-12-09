using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FTSvn.Data.Entities.Hrm.Hr
{
    [Table("HR_ASK_TRAN")]
    public class Hr_Ask
    {
        [Key]
        [Column("HR_ASK_ID")]
        public string? HR_ASK_ID { get; set; }

        [Column("HR_ASK_NAME")]
        public string? HR_ASK_NAME { get; set; }

        [Column("ASK_SHORT_NAME")]
        public string? ASK_SHORT_NAME { get; set; }

        [Column("ASK_DISPLAY")]
        public string? ASK_DISPLAY { get; set; }

        [Column("POINT_TARGET")]
        public decimal POINT_TARGET { get; set; }

        [Column("TOTAL_POINT")]
        public decimal TOTAL_POINT { get; set; }
    }
}
