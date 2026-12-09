using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTSvn.Data.Entities.JobTran
{
    [Table("JOB_TRAN_FRKEY_STEP")]
    public class JT_FrKey_Step
    {
        [Key]
        public Guid FR_KEY_STEP { get; set; }
        public string JOB_TRAN_ID { get; set; } = string.Empty;
        public string EMPLOYEE_ID { get; set; } = string.Empty;
        public string LIST_VIEW { get; set; } = string.Empty;
        public string LIST_STEP { get; set; } = string.Empty;
        public string DATA_HASH { get; set; } = string.Empty;
        
    }
}
