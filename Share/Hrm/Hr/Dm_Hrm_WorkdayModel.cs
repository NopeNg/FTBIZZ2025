using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Share.Hrm.Hr
{
    public class Dm_Hrm_WorkdayModel
    {
        [JsonPropertyName("WORKDAY_ID")] public string WORKDAY_ID { get; set; } = string.Empty;
        [JsonPropertyName("WORKDAY_NAME")] public string WORKDAY_NAME { get; set; } = string.Empty;
        [JsonPropertyName("ORDER_NUM")] public double ORDER_NUM { get; set; }
        [JsonPropertyName("LOT")] public string LOT { get; set; } = string.Empty;
    }
}
