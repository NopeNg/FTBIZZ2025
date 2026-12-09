using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTSvn.Data.Entities.JobTran
{
    [Table("JOB_TRAN_STATUS")]
    public class Job_Tran_Status
    {
        [Key]
        public string? JOB_TRAN_STATUS_ID { get; set; }
        public string? JOB_TRAN_STATUS_NAME { get; set; }
        public string? JOB_TRAN_STATUS_NAME_OTHER { get; set; }
        public string? USER_ID { get; set; }
        public string? ORGANIZATION_ID { get; set; }
        public int ACTIVE { get; set; }

    }
}
