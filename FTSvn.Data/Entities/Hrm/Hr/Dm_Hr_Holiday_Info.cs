using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTSvn.Data.Entities.Hrm.Hr
{
    [Table("DM_HR_HOLIDAY_INFO")]
    public class Dm_Hr_Holiday_Info
    {
        [Key] public int PR_KEY { get; set; }
        public string HOLIDAY_ID { get; set; } = string.Empty;
        public short HOLIDAY_YEAR { get; set; }
        public DateTime HOLIDAY_START { get; set; } = DateTime.MinValue;
        public DateTime HOLIDAY_END { get; set; } = DateTime.MinValue;
        public string USER_ID { get; set; } = string.Empty;
    }
}
