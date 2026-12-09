using Main.Utilities;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Main.Extensions
{
    public static class DictionaryExtensions
    {
        public static T GetValue<T>(this IDictionary<string, object> dict, string key, T? defaultValue = default)
        {
            if (dict == null || !dict.TryGetValue(key, out var value) || value == null || value == DBNull.Value)
            {
                return defaultValue!;
            }

            if (value is JsonElement je) {
                value = je.ToPlainObject();
                if (value == null)
                {
                    return defaultValue!;
                }
            }

            var targetType = typeof(T);

            // Handle Nullable<T>
            var underlyingType = Nullable.GetUnderlyingType(targetType);
            if (underlyingType != null)
            {
                targetType = underlyingType;
            }

            try
            {
                // string
                if (targetType == typeof(string))
                {
                    if(value is string s && string.IsNullOrEmpty(s))
                    {
                        if (defaultValue is string v && !string.IsNullOrWhiteSpace(v))
                        {
                            return (T)(object)v;
                        }
                    }
                    return (T)(object)value.ToString()!;
                }
                    

                // bool
                if (targetType == typeof(bool))
                    return (T)(object)(
                        value is bool b ? b :
                        value.ToString() == "1" ? true :
                        value.ToString() == "0" ? false :
                        Convert.ToBoolean(value)
                    );

                // short
                if (targetType == typeof(short))
                    return (T)(object)Convert.ToInt16(value);

                // int
                if (targetType == typeof(int))
                    return (T)(object)Convert.ToInt32(value);

                // long
                if (targetType == typeof(long))
                    return (T)(object)Convert.ToInt64(value);

                // decimal
                if (targetType == typeof(decimal))
                    return (T)(object)Convert.ToDecimal(value);

                // double
                if (targetType == typeof(double))
                    return (T)(object)Convert.ToDouble(value);

                // DateTime
                if (targetType == typeof(DateTime))
                    return (T)(object)Convert.ToDateTime(value);
                // Guid
                if (targetType == typeof(Guid))
                {
                    if (value is Guid g) return (T)(object)g;
                    if (Guid.TryParse(value.ToString(), out var guidResult))
                    {
                        return (T)(object)guidResult;
                    }
                    return (T)(object)Guid.Empty;
                }

                // Enum
                if (targetType.IsEnum)
                {
                    if (value is string s &&
                        Enum.TryParse(targetType, s, true, out var enumResult))
                    {
                        return (T)enumResult;
                    }

                    return (T)Enum.ToObject(targetType, value);
                }
            }
            catch
            {
                // fallback an toàn
                return defaultValue!;
            }

            throw new NotSupportedException(
                $"Type {targetType.Name} is not supported in GetValue()");
        }
        public static T GetValue<T>(this IDictionary<string, string> dict, string key, T? defaultValue = default)
        {
            if (dict == null || !dict.TryGetValue(key, out var value) || value == null)
            {
                return defaultValue!;
            }

            var targetType = typeof(T);

            // Handle Nullable<T>
            var underlyingType = Nullable.GetUnderlyingType(targetType);
            if (underlyingType != null)
            {
                targetType = underlyingType;
            }

            try
            {
                // string
                if (targetType == typeof(string))
                {
                    if (string.IsNullOrEmpty(value) && defaultValue is string v && !string.IsNullOrWhiteSpace(v))
                    {
                        return (T)(object)v;
                    }
                    return (T)(object)value;
                }
                    

                // bool
                if (targetType == typeof(bool))
                    return (T)(object)(
                        value.ToString() == "1" ? true :
                        value.ToString() == "0" ? false :
                        Convert.ToBoolean(value)
                    );

                // short
                if (targetType == typeof(short))
                    return (T)(object)Convert.ToInt16(value);

                // int
                if (targetType == typeof(int))
                    return (T)(object)Convert.ToInt32(value);

                // long
                if (targetType == typeof(long))
                    return (T)(object)Convert.ToInt64(value);

                // decimal
                if (targetType == typeof(decimal))
                    return (T)(object)Convert.ToDecimal(value);

                // double
                if (targetType == typeof(double))
                    return (T)(object)Convert.ToDouble(value);

                // DateTime
                if (targetType == typeof(DateTime))
                    return (T)(object)Convert.ToDateTime(value);
                // Guid
                if (targetType == typeof(Guid))
                {
                    if (Guid.TryParse(value.ToString(), out var guidResult))
                    {
                        return (T)(object)guidResult;
                    }
                    return (T)(object)Guid.Empty;
                }

                // Enum
                if (targetType.IsEnum)
                {
                    if (value is string s &&
                        Enum.TryParse(targetType, s, true, out var enumResult))
                    {
                        return (T)enumResult;
                    }

                    return (T)Enum.ToObject(targetType, value);
                }
            }
            catch
            {
                // fallback an toàn
                return defaultValue!;
            }

            throw new NotSupportedException(
                $"Type {targetType.Name} is not supported in GetValue()");
        }
        public static string ToQueryString(this IDictionary<string, object> dictionary)
        {
            try
            {
                if (dictionary == null || !dictionary.Any())
                {
                    return string.Empty;
                }

                // 1. Xây dựng các cặp key=value đã được mã hóa
                var encodedPairs = dictionary
                    // Lọc: chỉ lấy các cặp có giá trị khác null
                    .Where(kvp => kvp.Value != null)
                    .Select(kvp =>
                    {
                        // Key: Tên thuộc tính (string)
                        string key = kvp.Key;
                        // Value: Giá trị (object)
                        object propertyValue = kvp.Value;

                        // Chuyển giá trị thành chuỗi.
                        string value = propertyValue.ToString() ?? string.Empty; // Sẽ không null do đã lọc ở trên

                        // 2. Mã hóa URL cho key và value
                        string encodedKey = WebUtility.UrlEncode(key);
                        string encodedValue = WebUtility.UrlEncode(value);

                        return $"{encodedKey}={encodedValue}";
                    })
                    .Where(s => !string.IsNullOrEmpty(s)); // Loại bỏ các chuỗi rỗng nếu có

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
                // Trả về chuỗi rỗng nếu có bất kỳ lỗi nào xảy ra trong quá trình chuyển đổi
                return string.Empty;
            }
        }
        public static Exception AppendErrors<TKey, TValue>(this Exception ex, Dictionary<TKey, TValue> dataDict)
        where TKey : notnull
        {
            // Gọi lại overload có groupKey với giá trị mặc định là "Errors"
            return ex.AppendData("Errors", dataDict);
        }
        public static Exception AppendSource<TKey, TValue>(this Exception ex, Dictionary<TKey, TValue> dataDict)
        where TKey : notnull
        {
            // Gọi lại overload có groupKey với giá trị mặc định là "Errors"
            return ex.AppendData("Source", dataDict);
        }
        public static Exception AppendData<TKey, TValue>(this Exception ex, string groupKey, Dictionary<TKey, TValue> dataDict)
        where TKey : notnull
        {
            if (dataDict != null && !string.IsNullOrEmpty(groupKey))
            {
                if (!ex.Data.Contains(groupKey))
                {
                    ex.Data.Add(groupKey, dataDict);
                }
                //foreach (var kvp in dataDict)
                //{
                //    // Vì TKey đã ràng buộc không thể null nên đoạn check != null ở đây có thể lược bỏ luôn cho gọn
                //    if (!ex.Data.Contains(kvp.Key))
                //    {
                //        ex.Data.Add(kvp.Key, kvp.Value);
                //    }
                //}
            }
            return ex;
        }

        public static void MapValuesById<TModel, TEntity>(this Dictionary<string, TEntity> entityDict, IEnumerable<TModel> requests)
            where TModel : class
            where TEntity : class
        {
            if (entityDict == null || entityDict.Count == 0 || requests == null) return;

            var upKeyAccessor = AccessorCache.CreatePrimaryKey<TModel>();
            if (upKeyAccessor == null)
                throw new InvalidOperationException($"Entity '{typeof(TEntity).Name}' chưa được cấu hình: [Key]. Vui lòng mapping khóa chính!");

            foreach (var req in requests)
            {
                // 1. Lấy ID từ request
                var id = upKeyAccessor.Get(req)?.ToString();
                // 2. Tìm entity trong dictionary bằng ID (O(1) - cực nhanh)
                if (!string.IsNullOrEmpty(id) && entityDict.TryGetValue(id, out var entity))
                {
                    // Mapster: Cập nhật trực tiếp dữ liệu từ request vào entity tìm thấy
                    req.Adapt(entity);
                }
            }
        }

    }

}
