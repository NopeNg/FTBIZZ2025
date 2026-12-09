using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Auth
{
    [Table("SEC_USER")]
    public class Sec_User
    {
        [Key] public string USER_ID { get; set; } = string.Empty;
        public string USER_GROUP_ID { get; set; } = string.Empty;
        public string USER_NAME { get; set; } = string.Empty;
        public string USER_PASSWORD { get; set; } = string.Empty;
        public string EMPLOYEE_ID { get; set; } = string.Empty;
        public short ACTIVE { get; set; }
        public string ORGANIZATION_ID { get; set; } = string.Empty;
        public string USER_KEY { get; set; } = string.Empty;
        public string USER_TYPE { get; set; } = string.Empty;
        public short FIRST_LOGIN { get; set; }
        public DateTime CHANGEPASS_DATE { get; set; }
        public string LIST_USER_GROUP { get; set; } = string.Empty;
        public string PR_ORGANIZATION_LIST { get; set; } = string.Empty;
        public string ROLE_ID { get; set; } = string.Empty;

    }
}
