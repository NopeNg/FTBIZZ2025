using System.Collections;
using System.Collections.Concurrent;
using System.Net;
using System.Reflection;
using System.Text.Json;

namespace Main.Extensions
{
    public static class ObjectExtensions
    {
        private static readonly ConcurrentDictionary<Type, PropertyInfo[]> _cache = new();
        public static IDictionary<string, object?> ToDictionary(this object obj)
        {
            if (obj == null) throw new ArgumentNullException(nameof(obj));
            var type = obj.GetType();
            var props = _cache.GetOrAdd(type,t => t.GetProperties(BindingFlags.Public | BindingFlags.Instance));
            var dict = new Dictionary<string, object?>(props.Length);
            foreach (var p in props)
                dict[p.Name] = p.GetValue(obj);
            return dict;
        }
        public static string ToQueryString(this object obj)
        {
            try
            {
                if (obj == null)
                {
                    return string.Empty;
                }
                // 1. Lấy tất cả thuộc tính công khai (public properties)
                PropertyInfo[] properties = obj.GetType().GetProperties();
                // 2. Xây dựng các cặp key=value đã được mã hóa
                var encodedPairs = properties
                    // Lọc: chỉ lấy các thuộc tính có giá trị khác null
                    .Where(p => p.GetValue(obj, null) != null)
                    .Select(p =>
                    {
                        // Lấy giá trị của thuộc tính từ đối tượng obj
                        object propertyValue = p.GetValue(obj, null)!;

                        // Chuyển giá trị thành chuỗi. Nếu là null, trả về chuỗi rỗng (đã lọc ở trên)
                        string value = propertyValue?.ToString() ?? string.Empty;

                        // Mã hóa URL cho key và value
                        string encodedKey = WebUtility.UrlEncode(p.Name);
                        string encodedValue = WebUtility.UrlEncode(value);

                        return $"{encodedKey}={encodedValue}";
                    })
                    // Lọc lần nữa để đảm bảo không có cặp nào bị rỗng (ví dụ: key=)
                    .Where(s => !string.IsNullOrEmpty(s));

                // 3. Nối các cặp lại với nhau bằng dấu "&"
                string queryString = string.Join("&", encodedPairs);
                // 4. Chỉ thêm dấu '?' nếu chuỗi truy vấn thực sự có dữ liệu
                if (queryString.Length > 0)
                {
                    return "?" + queryString;
                }
                return string.Empty;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Chuyển đổi một object bất kỳ thành IEnumerable<string>
        /// </summary>
        public static IEnumerable<T> ToEnumerable<T>(this object? obj)
        {
            var result = new List<T>();

            if (obj is null)
                return result;

            // 1. Xử lý nếu là chuỗi JSON dạng mảng (VD: "[\"08\",\"09\"]")
            if (obj is string strVal)
            {
                strVal = strVal.Trim();
                if (strVal.StartsWith("[") && strVal.EndsWith("]"))
                {
                    try
                    {
                        var list = JsonSerializer.Deserialize<List<T>>(strVal);
                        if (list != null)
                        {
                            return list;
                        }
                    }
                    catch
                    {
                        try
                        {
                            var rawList = JsonSerializer.Deserialize<List<object>>(strVal);
                            if (rawList != null) obj = rawList;
                        }
                        catch { /* Bỏ qua */ }
                    }
                }
            }

            // 2. Xử lý nếu là JsonElement
            if (obj is JsonElement jsonElement)
            {
                switch (jsonElement.ValueKind)
                {
                    case JsonValueKind.String:
                        obj = jsonElement.GetString();
                        break;
                    case JsonValueKind.Number:
                        obj = jsonElement.GetRawText();
                        break;
                    case JsonValueKind.True:
                    case JsonValueKind.False:
                        obj = jsonElement.GetBoolean().ToString();
                        break;
                    case JsonValueKind.Array:
                        foreach (var el in jsonElement.EnumerateArray())
                        {
                            var val = el.ValueKind == JsonValueKind.String ? el.GetString() : el.GetRawText();
                            if (val is T typedVal)
                            {
                                result.Add(typedVal);
                            }
                            else if (val != null)
                            {
                                try
                                {
                                    var converted = (T)Convert.ChangeType(val, typeof(T));
                                    if (converted != null) result.Add(converted);
                                }
                                catch { }
                            }
                        }
                        return result;
                    case JsonValueKind.Null:
                        return result;
                    default:
                        obj = jsonElement.GetRawText();
                        break;
                }
            }

            // 3. Nếu bản thân object đã là kiểu T mong muốn (đơn lẻ)
            if (obj is T exactItem)
            {
                result.Add(exactItem);
                return result;
            }

            // 4. Nếu object là tập hợp khác (List, Array,...) nhưng không phải string
            if (obj is IEnumerable enumerable && obj is not string)
            {
                foreach (var item in enumerable)
                {
                    var actualItem = item;
                    if (item is JsonElement je)
                    {
                        actualItem = je.ValueKind == JsonValueKind.String ? je.GetString() : je.GetRawText();
                    }

                    if (actualItem is T typedItem)
                    {
                        result.Add(typedItem);
                    }
                    else if (actualItem != null)
                    {
                        try
                        {
                            var converted = (T)Convert.ChangeType(actualItem, typeof(T));
                            if (converted != null)
                            {
                                result.Add(converted);
                            }
                        }
                        catch { }
                    }
                }
                return result;
            }

            // 5. Trường hợp object đơn lẻ khác kiểu, cố gắng convert sang T
            try
            {
                var converted = Convert.ChangeType(obj, typeof(T));
                if (converted is T typedVal)
                {
                    result.Add(typedVal);
                }
            }
            catch { }

            return result;
        }

        /// <summary>
        /// Chuyển đổi một object bất kỳ thành List<string>
        /// </summary>
        public static List<T> GetList<T>(this object? obj)
        {
            return obj.ToEnumerable<T>().ToList();
        }
        public static string[] GetArray(this object? obj)
        {
            return obj.ToEnumerable<string>().ToArray();
        }
    }
}
