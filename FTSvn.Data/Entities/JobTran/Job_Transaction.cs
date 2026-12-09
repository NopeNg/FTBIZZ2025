using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTSvn.Data.Entities.JobTran
{
    [Table("JOB_TRANSACTION")]
    public class Job_Transaction
    {
        [Key] public Guid PR_KEY { get; set; }
        public Guid FR_KEY { get; set; } = Guid.Empty;
        public string FR_KEY_REFERENCE { get; set; } = string.Empty;
        public string JOB_TRAN_ID { get; set; } = string.Empty;
        public DateTime JOB_TRAN_DATE { get; set; } = DateTime.Now;
        public string JOB_TRAN_STATUS_ID { get; set; } = string.Empty;
        public string EMPLOYEE_ID { get; set; } = string.Empty;
        public string EMPLOYEE_ID_ASSIGN { get; set; } = string.Empty;
        public string EMPLOYEE_ID_ASSIGN_LIST { get; set; } = string.Empty;
        public string PR_ORGANIZATION_ID { get; set; } = string.Empty;
        public string JOB_COMMENT { get; set; } = string.Empty;
        public string JOB_ATTACH_FILE_URL { get; set; } = string.Empty;
        public string ORGANIZATION_ID { get; set; } = string.Empty;
        public string EMPLOYEE_ID_TRANSF { get; set; } = string.Empty;
        public string EMPLOYEE_ID_APPROVED { get; set; } = string.Empty;
        public string CONFIRM_STATUS_ID { get; set; } = string.Empty;
        public string USER_ID { get; set; } = string.Empty;
        public string TYPE_PLAN { get; set; } = string.Empty;
        public bool IS_SEND_MANAGER { get; set; } = false;
        public string EMPLOYEE_ID_ASSIGN_LIST_EXCLUDE { get; set; } = string.Empty;
        public string EMPLOYEE_ID_ASSIGN_ATTENDED { get; set; } = string.Empty;

    }

    public class Job_item
    {
        public bool Is_Zalo { get; set; }
        public bool Is_special { get; set; }
        public bool Is_Send_Email { get; set; }
        public bool Is_Line_Manage { get; set; }
        public bool Is_Check_Approval { get; set; }
        public string Employee_Id_Check { get; set; } = string.Empty;
        public string Employee_Name_Check { get; set; } = string.Empty;
        public string Employee_Id_Finish { get; set; } = string.Empty;
        public string Employee_Name_Finish { get; set; } = string.Empty;
        public string List_Employee_Id_Check { get; set; } = string.Empty;
        public string List_Employee_Id_Approved { get; set; } = string.Empty;
        public string Job_Tran_Status_Id_Finish { get; set; } = string.Empty;
        public DataTable? DM_CHECKER { get; set; }
        public DataTable? DM_APPROVER { get; set; }
        public DataTable? DM_ASSIGN { get; set; }
        
    }
}
