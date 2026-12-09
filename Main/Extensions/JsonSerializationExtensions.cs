using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Text.Json.Serialization;
namespace System.Text.Json
{
    public static class JsonSerializationExtensions
    {
        /// <summary>
        /// Tuần tự hóa danh sách đối tượng, chỉ bao gồm các thuộc tính được chỉ định 
        /// thông qua SelectivePropertyResolver. Sử dụng System.Text.Json.
        /// </summary>
        /// <param name="data">Danh sách GridRecord cần tuần tự hóa (đối tượng mở rộng).</param>
        /// <param name="columnsToInclude">Danh sách các tên thuộc tính (cột) được phép.</param>
        /// <returns>Chuỗi JSON đã được lọc.</returns>
        public static string SerializeWith<T>(this List<T> data, List<string> columnsToInclude = default!) where T : class
        {
            if (data == null) { return string.Empty; }
            JsonSerializerOptions options;
            // Lấy kiểu dữ liệu thực tế của phần tử trong danh sách
            if (columnsToInclude == null || columnsToInclude.Count == 0)
            {
                options = new JsonSerializerOptions
                {
                    // Giữ nguyên: không bỏ qua thuộc tính khi giá trị null
                    DefaultIgnoreCondition = JsonIgnoreCondition.Never,
                    // Thường là false để tối ưu dung lượng truyền tải
                    WriteIndented = false,
                    Converters = { new JsonDateTimeConverter() }
                };
            }
            else
            {
                Type elementType = typeof(T);
                // 1. Tạo Resolver: Truyền danh sách cột và kiểu dữ liệu
                PropertyJsonTypeInfoResolver resolver = new PropertyJsonTypeInfoResolver(columnsToInclude, elementType);
                // 2. Thiết lập Options
                options = new JsonSerializerOptions
                {
                    TypeInfoResolver = resolver,
                    // Giữ nguyên: không bỏ qua thuộc tính khi giá trị null
                    DefaultIgnoreCondition = JsonIgnoreCondition.Never,
                    WriteIndented = false, // Thường là false để tối ưu dung lượng truyền tải
                    Converters = { new JsonDateTimeConverter() }
                };
            }
            // 3. Serialize dữ liệu.
            return JsonSerializer.Serialize(data, options);
        }
    }
    public class PropertyJsonTypeInfoResolver : DefaultJsonTypeInfoResolver
    {
        private readonly HashSet<string> _allowedProperties;
        private readonly Type _targetType;
        private readonly IJsonTypeInfoResolver _defaultResolver = new DefaultJsonTypeInfoResolver();

        public PropertyJsonTypeInfoResolver(IEnumerable<string> allowedProperties, Type targetType)
        {
            // Chuyển sang HashSet để tra cứu tên thuộc tính nhanh chóng
            _allowedProperties = new HashSet<string>(allowedProperties, StringComparer.OrdinalIgnoreCase);
            _targetType = targetType;
        }

        public override JsonTypeInfo GetTypeInfo(Type type, JsonSerializerOptions options)
        {
            // 1. Lấy thông tin gốc (metadata)
            JsonTypeInfo jsonTypeInfo = base.GetTypeInfo(type, options);

            // Chỉ can thiệp vào kiểu dữ liệu mục tiêu và nếu có thuộc tính để lọc
            if (jsonTypeInfo.Type == _targetType &&
                jsonTypeInfo.Properties != null && jsonTypeInfo.Properties.Count > 0 &&
                _allowedProperties.Any())
            {
                // Lọc các thuộc tính ĐƯỢC PHÉP từ metadata gốc
                List<JsonPropertyInfo> allowedProps = jsonTypeInfo.Properties
                    .Where(prop => _allowedProperties.Contains(prop.Name))
                    .ToList();

                // 2. TẠO MỘT BẢN SAO MỚI CÓ THỂ SỬA ĐỔI (MUTABLE)
                JsonTypeInfo newTypeInfo = _defaultResolver.GetTypeInfo(_targetType, options)!;

                // 3. SỬA ĐỔI BẢN SAO BẰNG CÁCH LOẠI BỎ
                // Duyệt ngược từ dưới lên để RemoveAt an toàn khi đang loop
                for (int i = newTypeInfo.Properties.Count - 1; i >= 0; i--)
                {
                    var prop = newTypeInfo.Properties[i];

                    // Nếu tên thuộc tính không nằm trong danh sách được phép, xóa nó đi
                    if (!_allowedProperties.Contains(prop.Name))
                    {
                        newTypeInfo.Properties.RemoveAt(i);
                    }
                }
                return newTypeInfo; // Trả về bản sao đã lọc
            }
            return jsonTypeInfo; // Trả về metadata gốc nếu không cần lọc
        }
    }

    /// <summary>
    /// Bộ Converter custom định dạng Ngày Tháng chuẩn yyyy-MM-dd HH:mm:ss cho OPENJSON
    /// </summary>
    public class JsonDateTimeConverter : JsonConverter<DateTime>
    {
        public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => DateTime.Parse(reader.GetString()!);
        public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options) => writer.WriteStringValue(value.ToString("yyyy-MM-dd HH:mm:ss"));
    }
}
