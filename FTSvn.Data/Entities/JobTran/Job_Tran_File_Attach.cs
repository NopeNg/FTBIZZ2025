using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTSvn.Data.Entities.JobTran
{
    [Table("JOB_TRAN_FILE_ATTACH")]
    public class Job_Tran_File_Attach
    {
        [Key] public Guid PR_KEY { get; set; } = Guid.CreateVersion7();
        public Guid FR_KEY { get; set; } = Guid.Empty;
        public string FR_KEY_REFERENCE { get; set; } = string.Empty;
        public string JOB_TRAN_ID { get; set; } = string.Empty;
        public DateTime JOB_RQ_ATTACH_DATE { get; set; } = DateTime.Now;
        public string JOB_RQ_ATTACH_COMMENT { get; set; } = string.Empty;
        public string EMPLOYEE_ID { get; set; } = string.Empty;
        public string FILE_NAME { get; set; } = string.Empty;
        public string FILE_NAME_PATH { get; set; } = string.Empty;
        public object? FILE_NAME_ATTACH { get; set; } = string.Empty;
        public string USER_ID { get; set; } = string.Empty;
        public short ACTIVE { get; set; } = 1;
        public string ORGANIZATION_ID { get; set; } = string.Empty;
        public short IS_VIEW { get; set; }
        public string DESCRIPTION { get; set; } = string.Empty;
    }
}
