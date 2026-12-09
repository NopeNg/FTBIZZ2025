
using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using System.Data;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Main.Extensions
{
    public static class HttpRequestExtensions
    {
        
        public static string ToText(this HttpRequest Request, string key)
        {
            StringValues value;

            // 1. Ưu tiên kiểm tra Query String (dành cho GET)
            if (Request.Query.TryGetValue(key, out value))
            {
                if (StringValues.IsNullOrEmpty(value))
                {
                    return string.Empty;
                }
                return value.ToString();
            }

            // 2. Sau đó kiểm tra Form Data (dành cho POST/PUT với dữ liệu form)
            // Cần kiểm tra CanRead vì việc đọc Form là asynchronous và chỉ có thể đọc một lần.
            if (Request.HasFormContentType && Request.Form.TryGetValue(key, out value))
            {
                if (StringValues.IsNullOrEmpty(value))
                {
                    return string.Empty;
                }
                return value.ToString();
            }
            // 3. (Tùy chọn) Kiểm tra Route Data (Nếu giá trị là một phần của URL)
            // var routeValue = ControllerContext.RouteData.Values[key]?.ToString();
            // if (!string.IsNullOrEmpty(routeValue))
            // {
            //     return routeValue;
            // }

            return string.Empty;
        }
        public static Guid ToGuid(this HttpRequest Request, string key)
        {
            string value = Request.ToText(key);
            try
            {
                return new Guid(value);
            }
            catch (Exception)
            {
                return new Guid();
            }
        }
        public static bool ToBoolean(this HttpRequest Request, string key)
        {
            string value = Request.ToText(key);
            if (StringValues.IsNullOrEmpty(value))
            {
                return false;
            }
            bool result;
            // 2. Cố gắng chuyển đổi chuỗi thành bool một cách an toàn
            // Boolean.TryParse hỗ trợ "true", "false", "1", "0" (tùy thuộc vào văn hóa)
            // Tuy nhiên, Convert.ToBoolean trong C# thường chấp nhận "True", "False", 1, 0.
            // Sử dụng Boolean.TryParse an toàn hơn nhiều cho đầu vào từ request.
            if (bool.TryParse(value, out result))
            {
                return result;
            }
            // **Xử lý đặc biệt cho các giá trị số (1 hoặc 0)**
            // Đôi khi, người dùng gửi 1 hoặc 0. Boolean.TryParse có thể không nhận ra chúng.
            if (value == "1") return true;
            if (value == "0") return false;
            // Nếu không thể chuyển đổi, mặc định là false
            return false;
        }
        public static DateTime ToDateTime(this HttpRequest Request, string key)
        {
            string value = Request.ToText(key);
            if (string.IsNullOrEmpty(value))
                return DateTime.Now;
            else
                return Convert.ToDateTime(value);
        }
        public static DateTime ToDateTime1(this HttpRequest Request, string key)
        {
            string value = Request.ToText(key);
            if (string.IsNullOrEmpty(value))
                return new DateTime(1, 1, 1);
            else
                return Convert.ToDateTime(value);
        }
        public static Int16 ToInt16(this HttpRequest Request, string key)
        {
            string value = Request.ToText(key);
            if (string.IsNullOrEmpty(value))
                return 0;
            else
                return Convert.ToInt16(value);
        }
        public static Int32 ToInt32(this HttpRequest Request, string key)
        {
            string value = Request.ToText(key);
            if (string.IsNullOrEmpty(value))
                return 0;
            else
                return Convert.ToInt32(value);
        }
        public static Int64 ToInt64(this HttpRequest Request, string key)
        {
            string value = Request.ToText(key);
            if (string.IsNullOrEmpty(value))
                return 0;
            else
                return Convert.ToInt64(value);
        }
        public static double ToDouble(this HttpRequest Request, string key)
        {
            string value = Request.ToText(key);
            if (string.IsNullOrEmpty(value))
                return 0;
            else
                return Convert.ToDouble(value);
        }
        public static decimal ToDecimal(this HttpRequest Request, string key)
        {
            string value = Request.ToText(key);
            if (string.IsNullOrEmpty(value))
                return 0;
            else
                return Convert.ToDecimal(value);
        }
        public static DataTable ToDataTable(this HttpRequest Request, string key)
        {
            string value = Request.ToText(key);
            if (string.IsNullOrEmpty(value))
                return new DataTable("none");
            else
                return JsonConvert.DeserializeObject<DataTable>(value.ToString(), new NewJsonConverter()) ?? new DataTable("none");
        }
        public static string Injection(string str)
        {
            while (Regex.IsMatch(str, "--+|=+|\\;|(^drop\\s)+|(\\sdrop\\s)+|(^delete\\s)+|(\\sdelete\\s)+|(^update\\s)+|(\\supdate\\s)+|(^insert\\s)+|(\\sinsert\\s)+", RegexOptions.IgnoreCase))
            {
                str = Regex.Replace(str, "--+|=+|\\;|(^drop\\s)+|(\\sdrop\\s)+|(^delete\\s)+|(\\sdelete\\s)+|(^update\\s)+|(\\supdate\\s)+|(^insert\\s)+|(\\sinsert\\s)+", " ", RegexOptions.IgnoreCase);
            }
            return str;
        }
        public static string ToInjection(this HttpRequest Request, string key)
        {
            string value = Request.ToText(key);
            if (string.IsNullOrEmpty(value))
                return string.Empty;
            else
                return Injection(Convert.ToString(value));

        }
        public static string ToMenuId(this HttpRequest Request)
        {
            StringValues headerValue;

            // 1. Ưu tiên kiểm tra trong Headers
            if (Request.Headers.TryGetValue("MENU_ID", out headerValue))
            {
                // Kiểm tra xem Header có giá trị không
                if (!StringValues.IsNullOrEmpty(headerValue))
                {
                    // Trả về giá trị Header (lấy phần tử đầu tiên nếu có nhiều)
                    return headerValue.ToString();
                }
            }
            return Request.ToText("MENU_ID");
        }
        public static string[] RequestMenuId(this HttpRequest Request)
        {
            StringValues headerValues;

            // 1. Ưu tiên kiểm tra trong Headers
            if (Request.Headers.TryGetValue("MENU_ID", out headerValues))
            {
                // Kiểm tra xem có giá trị hợp lệ không (có thể là một mảng rỗng)
                if (!StringValues.IsNullOrEmpty(headerValues))
                {
                    // Chuyển đổi StringValues thành mảng string[]
                    return headerValues.ToArray()!;
                }
            }

            // 2. Nếu Headers rỗng hoặc không có, kiểm tra Query String/Form Data

            StringValues paramValues;

            // Cố gắng lấy từ Query String (thay thế một phần của Request.Params)
            if (Request.Query.TryGetValue("MENU_ID", out paramValues))
            {
                if (!StringValues.IsNullOrEmpty(paramValues))
                {
                    return paramValues.ToArray()!;
                }
            }

            // **LƯU Ý:** Để lấy Form Data, cần xử lý bất đồng bộ (Async) và kiểm tra Form.
            // Đây là cách lấy Form Data (tương đương với phần còn lại của Request.Params):
            if (Request.HasFormContentType)
            {
                if (Request.Form.TryGetValue("MENU_ID", out paramValues))
                {
                    if (!StringValues.IsNullOrEmpty(paramValues))
                    {
                        return paramValues.ToArray()!;
                    }
                }
            }

            // 3. Nếu không tìm thấy ở bất cứ đâu, trả về mảng string rỗng
            return Array.Empty<string>();
        }
        public static async Task<T?> ToEntity<T>(this HttpRequest Request, string key) where T : class
        {
            const string CacheKey = "BodyJsonDict";
            var httpContext = Request.HttpContext;
            // 1. Kiểm tra xem trong túi (Items) đã có dữ liệu parse sẵn chưa
            if (!httpContext.Items.TryGetValue(CacheKey, out var cachedDict))
            {
                // 2. Nếu chưa có thì mới đi đọc Body (Lần duy nhất)
                Request.EnableBuffering();
                using (var reader = new StreamReader(Request.Body, leaveOpen: true))
                {
                    var body = await reader.ReadToEndAsync();
                    Request.Body.Position = 0;

                    if (string.IsNullOrEmpty(body)) return default;

                    // Parse toàn bộ Body thành Dictionary để dùng dần
                    var dict = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(body,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    // Cất vào túi để lần sau gọi key khác không phải đọc lại stream
                    httpContext.Items[CacheKey] = dict;
                    cachedDict = dict;
                }
            }

            // 3. Lấy dữ liệu từ Dictionary đã cache
            if (cachedDict is Dictionary<string, JsonElement> dataDict && dataDict.TryGetValue(key, out JsonElement element))
            {
                return element.Deserialize<T>(new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }

            return default;
        }
    }
}
