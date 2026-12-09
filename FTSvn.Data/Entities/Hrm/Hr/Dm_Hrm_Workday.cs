using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTSvn.Data.Entities.Hrm.Hr
{
    [Table("DM_HRM_WORKDAY")]
    public class Dm_Hrm_Workday
    {
        [Key][Required]
        public string WORKDAY_ID { get; set; } = string.Empty;
        [Required]
        public string WORKDAY_NAME { get; set; } = string.Empty;
        public double ORDER_NUM { get; set; }
        public string? LOT { get; set; }
    }
}
