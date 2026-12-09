using Main.Utilities;
using Share.Hrm.Hr;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Hrm.Leave
{
    [Table("HR_EMPLOYEE_LEAVE")]
    public class Hr_Employee_LeaveModel
    {
        [JsonPropertyName("PR_KEY")][Key] public Guid PR_KEY { get; set; }
        [JsonPropertyName("FR_KEY")] public Guid FR_KEY { get; set; } = Guid.Empty;
        [JsonPropertyName("EMPLOYEE_ID")] public string EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("LEAVE_DATE")] public DateTime LEAVE_DATE { get; set; }
        [JsonPropertyName("LOT")] public string LOT { get; set; } = string.Empty;
        [JsonPropertyName("LEAVE_REASON_ID")] public string LEAVE_REASON_ID { get; set; } = string.Empty;
        [JsonPropertyName("COMMENTS")] public string COMMENTS { get; set; } = string.Empty;
        [JsonPropertyName("LEAVE_NUM_DAY")] public decimal LEAVE_NUM_DAY { get; set; } = 0m;
        [JsonPropertyName("USER_ID")] public string USER_ID { get; set; } = string.Empty;
        [JsonPropertyName("STATUS_LEAVE")] public string STATUS_LEAVE { get; set; } = string.Empty;
        [JsonPropertyName("SUB_EMPLOYEE_ID")] public string SUB_EMPLOYEE_ID { get; set; } = string.Empty;
        [JsonPropertyName("LEAVE_HOUR")] public decimal LEAVE_HOUR { get; set; } = 0m;
        [JsonPropertyName("LOCAL_NETWORK")] public string LOCAL_NETWORK { get; set; } = string.Empty;
        [JsonPropertyName("State")][JsonIgnore] public RowState State { get; set; } = RowState.Unchanged;
    }

    public class leaveNumDayRequest
    {
        public LeaveAboutModel row { get; set; } = new();
        public RowModel<Hr_Employee_LeaveModel> leaveModel { get; set; } = new();
        public Dictionary<string, string> dictWorkingDay { get; set; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        public List<Holiday> holidays = new();

    }
}
