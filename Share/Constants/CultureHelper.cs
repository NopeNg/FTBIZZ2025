using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Share.Constants
{
    public static class CultureHelper
    {
        // Dictionary dùng để tra cứu nhanh mã vùng
        private static readonly Dictionary<string, string> CultureMaps = new(StringComparer.OrdinalIgnoreCase)
        {
            { "CN", "zh-CN" },
            { "JP", "ja-JP" },
            { "KR", "ko-KR" },
            { "EN", "en-US" },
            { "VN", "vi-VN" }
        };

        /// <summary>
        /// Trả về mã Culture chuẩn dựa trên mã viết tắt (VN, EN, JP...)
        /// </summary>
        public static string GetCulture(string input)
        {
            if (string.IsNullOrEmpty(input)) return "vi-VN";

            // Nếu tìm thấy trong map thì lấy, không thì trả về chính nó (phòng khi truyền thẳng "en-GB")
            return CultureMaps.TryGetValue(input, out var mappedCulture)
                   ? mappedCulture
                   : input;
        }
    }
}
