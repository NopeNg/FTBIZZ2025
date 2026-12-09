using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Main.Extensions
{
    public static class StringExtensions
    {
        public static string ToQueryString(this string jsonData)
        {
            try
            {
                JObject jObject = JObject.Parse(jsonData);
                var queryBuilder = new StringBuilder();

                // Lặp qua tất cả các thuộc tính của đối tượng JSON
                foreach (var property in jObject.Properties())
                {
                    string key = property.Name;
                    string value = property.Value.ToString();

                    // 1. Thêm dấu & hoặc ?
                    if (queryBuilder.Length == 0)
                    {
                        queryBuilder.Append('?');
                    }
                    else
                    {
                        queryBuilder.Append('&');
                    }

                    // 2. Mã hóa URL cho cả key và value (rất quan trọng)
                    string encodedKey = WebUtility.UrlEncode(key);
                    string encodedValue = WebUtility.UrlEncode(value);

                    // 3. Nối cặp key=value
                    queryBuilder.Append($"{encodedKey}={encodedValue}");
                }

                return queryBuilder.ToString();
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Băm chuỗi, tách theo ký tự ngăn cách, lọc trùng và trả về chuỗi unique.
        /// Mặc định ký tự ngăn cách là dấu phẩy ','.
        /// </summary>
        public static string ToUniqueString(this string[] sources, char separator = ',')
        {
            // Chống null cho toàn bộ mảng đầu vào
            if (sources == null) return string.Empty;

            var assignSet = new HashSet<string>(StringComparer.Ordinal);
            foreach (var raw in sources)
            {
                // Chống null cho từng phần tử bên trong mảng
                if (raw == null || string.IsNullOrWhiteSpace(raw)) continue;

                int start = 0;
                while (start < raw.Length)
                {
                    int index = raw.IndexOf(separator, start);
                    if (index == -1) index = raw.Length;

                    string id = raw.Substring(start, index - start).Trim();
                    if (id.Length > 0) assignSet.Add(id);

                    start = index + 1;
                }
            }
            return assignSet.Count > 0 ? string.Join(separator, assignSet) : string.Empty;
        }

    }
}
