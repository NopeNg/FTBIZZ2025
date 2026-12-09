using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Share.Sys
{
    public class Sys_TranslateModel
    {
        [JsonPropertyName("RES_ID")]
        public string RES_ID { get; set; } = string.Empty;
        [JsonPropertyName("FORM_ID")]
        public string FORM_ID { get; set; } = string.Empty;
        [JsonPropertyName("VALUE_ID")]
        public string VALUE_ID { get; set; } = string.Empty;
        [JsonPropertyName("VN")]
        public string VN { get; set; } = string.Empty;
        [JsonPropertyName("CN")]
        public string CN { get; set; } = string.Empty;
        [JsonPropertyName("EN")]
        public string EN { get; set; } = string.Empty;
        [JsonPropertyName("JP")]
        public string JP { get; set; } = string.Empty;
        [JsonPropertyName("KR")]
        public string KR { get; set; } = string.Empty;
        [JsonPropertyName("LAOS")]
        public string LAOS { get; set; } = string.Empty;
        [JsonPropertyName("TW")]
        public string TW { get; set; } = string.Empty;

        public void SetText(string lang, string value)
        {
            switch (lang?.ToUpper())
            {
                case "VN": VN = value; break;
                case "CN": CN = value; break;
                case "EN": EN = value; break;
                case "JP": JP = value; break;
                case "KR": KR = value; break;
                case "LAOS": LAOS = value; break;
                case "TW": TW = value; break;

                /* Khi thêm ngôn ngữ mới, chỉ cần thêm case ở đây (hoặc dùng cấu trúc Dictionary nội bộ) */
                default: break;
            }
        }
        public string GetText(string lang)
        {
            var text = string.Empty;
            switch (lang?.ToUpper())
            {
                case "VN": text = VN; break;
                case "CN": text = CN; break;
                case "EN": text = EN; break;
                case "JP": text = JP; break;
                case "KR": text = KR; break;
                case "LAOS": text = LAOS; break;
                case "TW": text = TW; break;

                /* Khi thêm ngôn ngữ mới, chỉ cần thêm case ở đây (hoặc dùng cấu trúc Dictionary nội bộ) */
                default: break;
            }
            return text;
        }
    }

    public class TranslateValueDefault
    {
        public string res_id { get; set; } = string.Empty;
        public string form_id { get; set; } = string.Empty;
        public string value_id { get; set; } = string.Empty;
        public string value_text { get; set; } = string.Empty;
    }
}
