using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace FTSvn.Data.Entities.Auth
{
    [Table("SEC_USER_GROUP")]
    public class Sec_User_Group
    {
        [Key] public string USER_GROUP_ID { get; set; } = string.Empty;
        public string USER_GROUP_NAME { get; set; } = string.Empty;
        public short ACTIVE { get; set; }
        public string MODULE_LIST { get; set; } = string.Empty;
        public string ORGANIZATION_LIST { get; set; } = string.Empty;
        public string PR_ORGANIZATION_LIST { get; set; } = string.Empty;
        public bool IS_PORTAL { get; set; }
    }
}
