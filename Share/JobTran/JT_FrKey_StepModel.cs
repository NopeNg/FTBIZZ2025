using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Share.JobTran
{
    public class JT_FrKey_StepModel
    {
        public Guid FR_KEY_STEP { get; set; }
        public string JOB_TRAN_ID { get; set; } = string.Empty;
        public string EMPLOYEE_ID { get; set; } = string.Empty;
        public string LIST_VIEW { get; set; } = string.Empty;
        public string LIST_STEP { get; set; } = string.Empty;
        public string DATA_HASH { get; set; } = string.Empty;
    }
    
}
