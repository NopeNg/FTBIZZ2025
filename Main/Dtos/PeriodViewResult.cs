using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Main.Dtos
{
    public class PeriodViewResult
    {
        [JsonPropertyName("YearView")] public int YearView { get; set; }
        [JsonPropertyName("MonthView")]  public int MonthView { get; set; }
        [JsonPropertyName("Day_Start_Month")] public DateTime Day_Start_Month { get; set; }
        [JsonPropertyName("Day_End_Month")] public DateTime Day_End_Month { get; set; }
        [JsonPropertyName("Day_Start_Year")] public DateTime Day_Start_Year { get; set; }
        [JsonPropertyName("Day_End_Year")] public DateTime Day_End_Year { get; set; }
    }
}
