using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Hrm.DM
{
    [Table("DM_REASON_ERR_TIMESHEET")]
    public class Dm_Reason_Err_TimesheetModel
    {
        [Key][JsonPropertyName("REASON_ERR_ID")]
        public string REASON_ERR_ID { get; set; } = string.Empty;

        [JsonPropertyName("REASON_ERR_NAME")]
        public string REASON_ERR_NAME { get; set; } = string.Empty;
        [JsonPropertyName("REASON_ERR_DESCRIPTIONS")]
        public string REASON_ERR_DESCRIPTIONS { get; set; } = string.Empty;
        [JsonPropertyName("IS_DX")]
        public short IS_DX { get; set; }

        [JsonPropertyName("ACTIVE")]
        public short ACTIVE { get; set; }
        
    }
}
