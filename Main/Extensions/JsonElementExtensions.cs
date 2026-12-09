using System;
using System.Data;
using System.Globalization;
using System.Text.Json;
using Newtonsoft.Json;

namespace Main.Extensions
{
    public static class JsonElementExtensions
    {
        /* =========================
         * STRING
         * ========================= */
        public static string? GetText(this JsonElement json, string name)
            => json.TryGetProperty(name, out var p)
                && p.ValueKind == JsonValueKind.String
                ? p.GetString() ?? string.Empty
                : string.Empty;

        /* =========================
         * BOOLEAN
         * ========================= */
        public static bool GetBool(this JsonElement json, string name)
            => json.TryGetProperty(name, out var p)
               && (p.ValueKind == JsonValueKind.True || p.ValueKind == JsonValueKind.False)
                ? p.GetBoolean()
                : false;

        /* =========================
         * GUID
         * ========================= */
        public static Guid GetGuid(this JsonElement json, string name)
        {
            if (!json.TryGetProperty(name, out var p))
                return Guid.Empty;

            if (p.ValueKind == JsonValueKind.String &&
                Guid.TryParse(p.GetString(), out var guid))
                return guid;

            return Guid.Empty;
        }

        /* =========================
         * DATETIME
         * ========================= */
        public static DateTime GetDateTime(this JsonElement json, string name)
        {
            if (!json.TryGetProperty(name, out var p))
                return DateTime.Now;

            if (p.ValueKind == JsonValueKind.String &&
                DateTime.TryParse(p.GetString(), CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var dt))
                return dt;

            return DateTime.Now;
        }

        public static DateTime GetDateTimeMin(this JsonElement json, string name)
        {
            if (!json.TryGetProperty(name, out var p))
                return new DateTime(1, 1, 1);

            if (p.ValueKind == JsonValueKind.String &&
                DateTime.TryParse(p.GetString(), CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var dt))
                return dt;

            return new DateTime(1, 1, 1);
        }

        /* =========================
         * INT
         * ========================= */
        public static short GetInt16(this JsonElement json, string name)
            => json.TryGetProperty(name, out var p) && p.TryGetInt16(out var v)
                ? v
                : (short)0;

        public static int GetInt32(this JsonElement json, string name)
            => json.TryGetProperty(name, out var p) && p.TryGetInt32(out var v)
                ? v
                : 0;

        public static long GetInt64(this JsonElement json, string name)
            => json.TryGetProperty(name, out var p) && p.TryGetInt64(out var v)
                ? v
                : 0L;

        /* =========================
         * FLOAT / DECIMAL
         * ========================= */
        public static double GetDouble(this JsonElement json, string name)
            => json.TryGetProperty(name, out var p) && p.TryGetDouble(out var v)
                ? v
                : 0d;

        public static decimal GetDecimal(this JsonElement json, string name)
            => json.TryGetProperty(name, out var p) && p.TryGetDecimal(out var v)
                ? v
                : 0m;

        /* =========================
         * DATATABLE
         * ========================= */
        public static DataTable GetDataTable(this JsonElement json, string name)
        {
            if (!json.TryGetProperty(name, out var p))
                return new DataTable("none");

            try
            {
                var raw = p.GetRawText();
                return JsonConvert.DeserializeObject<DataTable>(
                           raw,
                           new NewJsonConverter()
                       ) ?? new DataTable("none");
            }
            catch
            {
                return new DataTable("none");
            }
        }

        public static T? GetModel<T>(this JsonElement element, string name) where T : class
        {
            // 1. Kiểm tra xem element hiện tại có phải là Object không
            // Nếu không phải Object thì không thể có Property theo name được
            if (element.ValueKind != JsonValueKind.Object)
            {
                return default;
            }

            // 2. Thử lấy property theo tên
            if (!element.TryGetProperty(name, out JsonElement property))
            {
                return default; // Không tìm thấy key này
            }

            // 3. Kiểm tra nếu property là null
            if (property.ValueKind == JsonValueKind.Null || property.ValueKind == JsonValueKind.Undefined)
            {
                return default;
            }

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            try
            {
                // 4. Deserialize property vừa tìm được
                return System.Text.Json.JsonSerializer.Deserialize<T>(property.GetRawText(), options);
            }
            catch (System.Text.Json.JsonException)
            {
                return default;
            }
        }

        /// <summary>
        /// Convert JsonElement (object) thành Dictionary<string, object> thuần
        /// </summary>
        public static Dictionary<string, object?> ToDictionary(
            this JsonElement element)
        {
            if (element.ValueKind != JsonValueKind.Object)
                throw new InvalidOperationException("JsonElement is not an object");

            return element.EnumerateObject()
                .ToDictionary(p => p.Name, p => p.Value.ToObject());
        }

        /// <summary>
        /// Convert JsonElement thành object thuần (bool, string, List, Dictionary…)
        /// </summary>
        public static object? ToObject(this JsonElement element)
        {
            return element.ValueKind switch
            {
                JsonValueKind.String => element.GetString(),
                JsonValueKind.Number => element.TryGetInt64(out var l) ? l
                                       : element.TryGetDouble(out var d) ? d
                                       : null,
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                JsonValueKind.Null => null,
                JsonValueKind.Object => element.EnumerateObject()
                    .ToDictionary(x => x.Name, x => x.Value.ToObject()),
                JsonValueKind.Array => element.EnumerateArray()
                    .Select(e => e.ToObject())
                    .ToList(),
                _ => null
            };
        }

        public static T? ToModel<T>(this JsonElement element) where T : class
        {
            // Kiểm tra nếu element là null (JSON null) thì trả về null
            if (element.ValueKind == JsonValueKind.Null || element.ValueKind == JsonValueKind.Undefined)
            {
                return default;
            }

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            try
            {
                // Deserialize từ JsonElement sang kiểu T
                return System.Text.Json.JsonSerializer.Deserialize<T>(element.GetRawText(), options);
            }
            catch (System.Text.Json.JsonException)
            {
                // Nếu format JSON không khớp với class T, trả về null
                return default;
            }
        }

    }
}
