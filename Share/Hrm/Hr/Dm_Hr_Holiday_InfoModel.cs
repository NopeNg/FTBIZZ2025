using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Hrm.Hr
{
    public class Dm_Hr_Holiday_InfoModel
    {
    }
    public class Holiday
    {
        [JsonPropertyName("HOLIDAY_ID")] public string HOLIDAY_ID { get; set; } = string.Empty;
        [JsonPropertyName("HOLIDAY_YEAR")] public short HOLIDAY_YEAR { get; set; }
        [JsonPropertyName("HOLIDAY_START")] public DateTime HOLIDAY_START { get; set; } = DateTime.MinValue;
        [JsonPropertyName("HOLIDAY_END")] public DateTime HOLIDAY_END { get; set; } = DateTime.MinValue;
    }
    public static class HolidayExtentions
    {
        public static bool IsHoliday(this List<Holiday> holidays, DateTime dateHoliday)
        {
            bool isHoliday = false;
            for (int i = 0; i < holidays.Count; i++)
            {
                if (dateHoliday >= holidays[i].HOLIDAY_START && dateHoliday <= holidays[i].HOLIDAY_END)
                {
                    isHoliday = true;
                    break;
                }
            }
            return isHoliday;
        }
    }
}
