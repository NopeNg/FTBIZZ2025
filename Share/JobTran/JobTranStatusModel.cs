using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Share.JobTran
{
    public class JobTranStatusModel
    {
        public string? JOB_TRAN_STATUS_ID { get; set; }
        public string? JOB_TRAN_STATUS_NAME { get; set; }
        public string? JOB_TRAN_STATUS_NAME_OTHER { get; set; }
        public string? USER_ID { get; set; }
        public string? ORGANIZATION_ID { get; set; }
        public short ACTIVE { get; set; }
    }
}
