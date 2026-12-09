using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Main.Dtos
{
    public class PeriodItem
    {
        [JsonPropertyName("INT_MONTH")] public int INT_MONTH { get; set; }
        [JsonPropertyName("DAY_START")] public DateTime DAY_START { get; set; }
        [JsonPropertyName("DAY_END")] public DateTime DAY_END { get; set; }
    }
}
