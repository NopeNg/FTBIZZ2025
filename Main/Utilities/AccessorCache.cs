using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;

namespace Main.Utilities
{
    public static class AccessorCache
    {
        private static readonly ConcurrentDictionary<string, Delegate> _cache = new();

        // Lấy Delegate cho Getter: (T obj) => (object)obj.Property
        public static Func<T, object> GetGetter<T>(string propertyName)
        {
            var key = $"get_{typeof(T).FullName}_{propertyName}";
            return (Func<T, object>)_cache.GetOrAdd(key, _ =>
            {
                var propertyInfo = typeof(T).GetProperty(propertyName);
                if (propertyInfo == null || !propertyInfo.CanRead)
                {
                    /* Chạy hàm rỗng sẽ nhẹ và tiết kiệm time hơn là throw lỗi (trường hợp hàng vạn dòng dữ liệu) */
                    return (Func<T, object>)(obj => null!);
                }
                var parameter = Expression.Parameter(typeof(T), "x");
                var property = Expression.Property(parameter, propertyInfo);
                var cast = Expression.Convert(property, typeof(object));
                return Expression.Lambda<Func<T, object>>(cast, parameter).Compile();
            });
        }

        // Lấy Delegate cho Setter: (T obj, object value) => obj.Property = (PropertyType)value
        public static Action<T, object> GetSetter<T>(string propertyName)
        { 
            /* Hàm Cache GetGetter, GetSetter thì truyền nhiều tham số => thì phải đưa tất cả vào key. 
             * Vi nó sẽ cache hàm và chạy nhầm hàm tại thời điểm runtime do trùng key
             */
            var key = $"set_{typeof(T).FullName}_{propertyName}";
            return (Action<T, object>)_cache.GetOrAdd(key, _ =>
            {
                var propertyInfo = typeof(T).GetProperty(propertyName);
                if (propertyInfo == null || !propertyInfo.CanWrite)
                {
                    /* Chạy hàm rỗng sẽ nhẹ và tiết kiệm time hơn là throw lỗi (trường hợp hàng vạn dòng dữ liệu) */
                    return (Action<T, object>)((obj, val) => { });
                }
               
                //if (propertyInfo == null)
                //{
                //    throw new ArgumentException($"Property '{propertyName}' was not found on type '{typeof(T).FullName}'.");
                //}
                //// 2. Kiểm tra quyền ghi (CanWrite)
                //if (!propertyInfo.CanWrite)
                //{
                //    throw new InvalidOperationException($"Property '{propertyName}' is read-only and cannot be set.");
                //}

                var parameter = Expression.Parameter(typeof(T), "x");
                var value = Expression.Parameter(typeof(object), "v");

                // Logic xử lý: Nếu property có thể null (Nullable hoặc Reference Type) 

                Expression castValue;
                if (propertyInfo.PropertyType.IsValueType && Nullable.GetUnderlyingType(propertyInfo.PropertyType) == null)
                {
                    // Nếu là kiểu ValueType (int, bool...) mà không phải Nullable:
                    // Cần ép kiểu về đúng loại đó (mặc định giá trị là default(T) nếu null)
                    castValue = Expression.Condition(
                        Expression.Equal(value, Expression.Constant(null)),
                        Expression.Default(propertyInfo.PropertyType),
                        Expression.Convert(value, propertyInfo.PropertyType)
                    );
                }
                else
                {
                    // Nếu là ReferenceType (string, class...) hoặc Nullable<T> (int?)
                    // Thì cứ ép kiểu bình thường, null vẫn được chấp nhận
                    castValue = Expression.Convert(value, propertyInfo.PropertyType);
                }

                var property = Expression.Property(parameter, propertyInfo);
                var assign = Expression.Assign(property, castValue);

                return Expression.Lambda<Action<T, object>>(assign, parameter, value).Compile();
            });
        }

        public class FieldAccessor<T>
        {
            public string Field { get; }
            public Func<T, object> Get { get; }
            public Action<T, object> Set { get; }

            public FieldAccessor(string field, Func<T, object> get, Action<T, object> set)
            {
                Field = field;
                Get = get;
                Set = set;
            }
        }
        public static FieldAccessor<T> CreateField<T>(string fieldName)
        {
            return new FieldAccessor<T>(
                fieldName,
                GetGetter<T>(fieldName),
                GetSetter<T>(fieldName)
            );
        }

        /// <summary>
        /// Cache lại khóa chính độc nhất của bảng
        /// </summary>
        private static readonly ConcurrentDictionary<string, object> _cachePrimaryKey = new();
        /// <summary>
        /// Trường hợp 1: Dành cho bảng có duy nhất 1 khóa chính (Primary Key).
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public static FieldAccessor<T> CreatePrimaryKey<T>() where T: class
        {
            var cacheKey = $"pk_{typeof(T).FullName}";
            return (FieldAccessor<T>)_cachePrimaryKey.GetOrAdd(cacheKey, _ =>
            {
                var keyProperties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.GetCustomAttribute<KeyAttribute>() != null)
                .ToList();

                if (!keyProperties.Any())
                {
                    throw new InvalidOperationException($"Không tìm thấy thuộc tính nào được đánh dấu [Key] trên type '{typeof(T).FullName}'.");
                }

                if (keyProperties.Count > 1)
                {
                    var keysName = string.Join(", ", keyProperties.Select(p => p.Name));
                    throw new InvalidOperationException($"Type '{typeof(T).FullName}' có nhiều hơn 1 khóa chính ({keysName}). Vui lòng dùng hàm lấy danh sách khóa chính thay vì CreatePrimaryKey.");
                }

                return CreateField<T>(keyProperties[0].Name);
            });
        }

        /// <summary>
        /// Cache riêng cho danh sách nhiều khóa chính (Composite Keys)
        /// </summary>
        private static readonly ConcurrentDictionary<string, object> _cachePrimaryKeys = new();
        /// <summary>
        /// Trường hợp 2: Dành cho bảng có NHIỀU khóa chính (Composite Primary Key).
        /// Trả về danh sách List<FieldAccessor<T>> được cache riêng biệt.
        /// </summary>
        public static List<FieldAccessor<T>> CreatePrimaryKeys<T>() 
            where T : class
        {
            var cacheKey = $"pks_{typeof(T).FullName}";
            return (List<FieldAccessor<T>>)_cachePrimaryKeys.GetOrAdd(cacheKey, _ =>
            {
                var keyProperties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.GetCustomAttribute<KeyAttribute>() != null)
                    .ToList();

                if (!keyProperties.Any())
                {
                    throw new InvalidOperationException($"Không tìm thấy thuộc tính nào được đánh dấu [Key] trên type '{typeof(T).FullName}'.");
                }

                return keyProperties.Select(prop => CreateField<T>(prop.Name)).ToList();
            });
        }

    }
}
