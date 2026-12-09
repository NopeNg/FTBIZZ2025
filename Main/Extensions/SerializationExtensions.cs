using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Collections.Generic;
using System.Reflection;

namespace Newtonsoft.Json
{
    public static class SerializationExtensions
    {
        /// <summary>
        /// Tuần tự hóa danh sách GridRecord, chỉ bao gồm các thuộc tính được chỉ định.
        /// </summary>
        /// <param name="data">Danh sách GridRecord cần tuần tự hóa (đối tượng mở rộng).</param>
        /// <param name="columnsToInclude">Danh sách các tên thuộc tính (cột) được phép.</param>
        /// <returns>Chuỗi JSON đã được lọc.</returns>
        public static string SerializeObjectWith<T>(this List<T> data, List<string> columnsToInclude = default!) where T : class
        {
            if (data == null)
            {
                return string.Empty;
            }
            JsonSerializerSettings settings;
            if (columnsToInclude == null || columnsToInclude.Count == 0)
            {
                settings = new JsonSerializerSettings
                {
                    // Cài đặt thành Include, đảm bảo giá trị NULL được ghi vào JSON.
                    NullValueHandling = NullValueHandling.Include
                };
            }
            else
            {
                // Lấy kiểu dữ liệu mục tiêu (Type của T)
                Type targetType = typeof(T);
                // 1. Tạo Resolver tùy chỉnh
                PropertyContractResolver resolver = new PropertyContractResolver(columnsToInclude, targetType);
                // 2. Khởi tạo Settings
                settings = new JsonSerializerSettings
                {
                    ContractResolver = resolver,
                    // Cài đặt thành Include, đảm bảo giá trị NULL được ghi vào JSON.
                    NullValueHandling = NullValueHandling.Include
                };
            }
            // 3. Serialize dữ liệu
            return JsonConvert.SerializeObject(data, settings);
        }
    }

    /// <summary>
    /// Resolver tùy chỉnh để chỉ tuần tự hóa các thuộc tính được chỉ định
    /// cho một kiểu dữ liệu mục tiêu.
    /// </summary>
    public class PropertyContractResolver : DefaultContractResolver
    {
        private readonly HashSet<string> _allowedProperties;
        private readonly Type _targetType;

        public PropertyContractResolver(IEnumerable<string> allowedProperties, Type targetType)
        {
            _allowedProperties = new HashSet<string>(allowedProperties, StringComparer.OrdinalIgnoreCase);
            _targetType = targetType;
        }

        protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
        {
            // Gọi phương thức cơ sở để tạo JsonProperty mặc định
            JsonProperty property = base.CreateProperty(member, memberSerialization);

            // Chỉ áp dụng logic lọc cho kiểu dữ liệu mục tiêu đã được truyền vào
            if (member.DeclaringType == _targetType)
            {
                if (!_allowedProperties.Contains(property.PropertyName!))
                {
                    // Vô hiệu hóa serialization cho các cột không được cho phép.
                    property.ShouldSerialize = instance => false;
                }
                // KHÔNG CẦN ELSE: Nếu thuộc tính nằm trong danh sách cho phép, 
                // ShouldSerialize sẽ giữ nguyên giá trị mặc định của nó (thường là null, có nghĩa là luôn serialize)
            }

            return property;
        }
    }

}
