using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Share.JobTran
{
    public class ArgsStep
    {
        public string tableName { get; set; } = string.Empty;
        public IDictionary<string, object>? applyRow { get; set; }
        public ApplyInfo? applyInfo { get; set; }
        public Dictionary<int, eStep>? eStepdic { get; set; }
        public string JOB_TRAN_ID { get; set; } = string.Empty;
        public string EMPLOYEE_ID { get; set; } = string.Empty;
        public string PR_ORG_ID { get; set; } = string.Empty;
        public string POSITION_ID { get; set; } = string.Empty;
        public int STEP_NUM { get; set; } = 0;
        public string PR_ORG_CONTLY { get; set; } = string.Empty;
        public string LIST_VIEW { get; set; } = string.Empty;
        public string LIST_STEP { get; set; } = string.Empty;
        public List<StepRecord> DM_STEP { get; set; } = new();
        public List<StepRecord> DM_VIEWER { get; set; } = new();
        public List<StepRecord> DM_CHECKER { get; set; } = new();
        public List<StepRecord> DM_APPROVER { get; set; } = new();
    }
}
