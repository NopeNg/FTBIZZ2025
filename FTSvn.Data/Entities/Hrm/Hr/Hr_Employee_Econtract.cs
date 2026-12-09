using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FTSvn.Data.Entities.Hrm.Hr
{
    [Table("HR_EMPLOYEE_ECONTRACT")]
    public class Hr_Employee_Econtract
    {
        [Key]
        public Guid PR_KEY { get; set; }

        public Guid? FR_KEY { get; set; }

        public string? PR_KEY_TRAN_NO { get; set; }

        public string? EMPLOYEE_ID { get; set; }

        public string? EMPLOYEE_SIGN_TYPE_ID { get; set; }

        public string? EMPLOYEE_SIGN_STATUS_ID { get; set; }

        public DateTime? EMPLOYEE_SIGN_DATE { get; set; }

        public string? EMPLOYEE_SIGN { get; set; }

        public string? MANAGER_ID { get; set; }

        public string? MANAGER_SIGN_TYPE_ID { get; set; }

        public string? MANAGER_SIGN_STATUS_ID { get; set; }

        public DateTime? MANAGER_SIGN_DATE { get; set; }

        public string? MANAGER_SIGN { get; set; }

        public string? COMMENTS { get; set; }

        public string? USER_ID { get; set; }

        public DateTime? CREATED_DATE { get; set; }

        public string? CREATED_ID { get; set; }

        public byte[]? FILE_CONTRACT { get; set; }

        public string? MANAGER_COMMENTS { get; set; }

        public string? EXPIRE_VIEW_CODE { get; set; }

        public DateTime? EXPIRE_VIEW_DATE { get; set; }

        public DateTime? START_DATE_CONTRACT { get; set; }

        public string? PR_ORGANIZATION_ID { get; set; }

        public string? ECONTRACT_NO { get; set; }

        public short? NUM_PRINT { get; set; }

        public string? PRINT_HISTORY { get; set; }

        public string? DATA_TYPE { get; set; }

        public short? IS_CHECK { get; set; }

        public int? EMAIL_SENT_COUNT { get; set; }

        public string? EMPLOYEE_CHECK_ID { get; set; }

        public string? CHECK_STATUS_ID { get; set; }

        public DateTime? CHECK_DATE { get; set; }

        public string? CHECK_COMMENTS { get; set; }

        public string? ECONTRACT_SOURCE_ID { get; set; }

        public short? IS_INPUT_VCONTRACT { get; set; }
    }
}