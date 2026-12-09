using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;

namespace Main.Extensions
{
    public static class DataReaderExtensions
    {
        private static readonly ConcurrentDictionary<(Type, string), Delegate> _mapperCache = new();
        public static string GetColumnSignature(this DbDataReader reader)
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                if (i > 0) sb.Append(';');
                sb.Append(reader.GetName(i));
                // Kèm luôn kiểu dữ liệu của cột vào signature để an toàn tuyệt đối nếu đổi kiểu dữ liệu mà cùng tên cột
                sb.Append('|').Append(reader.GetDataTypeName(i));
            }
            return sb.ToString();
        }
        /// <summary>
        /// Hàm biên dịch code cho tốc độ cao
        /// 1. Phân tích cấu trúc (Metadatas Inspection). Reflection chỉ một lần duy nhất.
        /// 2. Sinh mã biểu thức (Expression Tree Generation).
        /// 3. Biên dịch thành Delegate siêu tốc .Compile()
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="reader"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        private static Func<DbDataReader, TEntity> CompileMapper<TEntity>(this DbDataReader reader)
        {
            // 1. Khai báo Constructor cục bộ (chỉ khởi tạo 1 lần duy nhất)
            static ConstructorInfo GetCtor() => typeof(InvalidCastException).GetConstructor(new[] { typeof(string), typeof(Exception) })!;
            var invalidCastCtor = GetCtor();

            // 2. Viết local function TryCatch ngay trong này luôn
            Expression CreateTryCatch(Expression assign, Type targetType, string colName, string propName)
            {
                var ex = Expression.Parameter(typeof(Exception), "ex");
                var errorMsg = Expression.Constant($"[Mapper Error] Cột '{colName}' (Property: {propName}): ");
                var newException = Expression.New(invalidCastCtor, errorMsg, ex);
                var throwExpr = Expression.Throw(newException, targetType);

                return Expression.TryCatch(assign, Expression.Catch(ex, throwExpr));
            }
            // 3. TẠO DICTIONARY CỘT TỪ READER TRUYỀN VÀO (Chỉ chạy 1 lần duy nhất lúc compile)
            var colMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < reader.FieldCount; i++)
            {
                colMap[reader.GetName(i)] = i;
            }
            // 3. Hàm an toàn lấy index (trả về -1 nếu câu lệnh SQL không có cột này)
            static int GetOrdinalSafe(Dictionary<string, int> map, string columnName)
            {
                return map.TryGetValue(columnName, out var idx) ? idx : -1;
            }

            var readerParam = Expression.Parameter(typeof(DbDataReader), "reader");
            var entity = Expression.Variable(typeof(TEntity), "entity");
            var assignments = new List<Expression> { Expression.Assign(entity, Expression.New(typeof(TEntity))) };

            // Helper để lấy method an toàn, loại bỏ hoàn toàn cảnh báo null reference
            MethodInfo GetRequiredMethod(Type type, string name, params Type[] types) =>
                type.GetMethod(name, types) ?? throw new InvalidOperationException($"Không tìm thấy {name} trong {type.Name}");

            var colMapConst = Expression.Constant(colMap);
            // Thêm getOrdinalMethod này để lấy method GetOrdinal nhận tham số kiểu string:
            // Mục đích GetOrdinal: Tra cứu số thứ tự (index) của cột dựa vào tên cột ngay tại thời điểm chạy (runtime).
            var getOrdinalSafeMethod = ((Func<Dictionary<string, int>, string, int>)GetOrdinalSafe).Method;
            var isDbNullMethod = GetRequiredMethod(typeof(DbDataReader), "IsDBNull", typeof(int));
            var getValueMethod = GetRequiredMethod(typeof(DbDataReader), "GetValue", typeof(int));

            var propDict = typeof(TEntity).GetProperties()
                .Where(p => p.CanWrite)
                .ToDictionary(p => p.Name, p => p, StringComparer.OrdinalIgnoreCase);

            foreach (var kvp in propDict)
            {
                string colName = kvp.Key;
                var prop = kvp.Value;

                var colNameConst = Expression.Constant(colName);

                // Gọi GetOrdinalSafe để lấy index động lúc runtime (-1 nếu không có)
                var colIndex = Expression.Call(null, getOrdinalSafeMethod, colMapConst, colNameConst);
                //Tạo biểu thức check xem colIndex có âm (< 0) hay không
                var isNegative = Expression.LessThan(colIndex, Expression.Constant(0));
                var isDbNull = Expression.Call(readerParam, isDbNullMethod, colIndex);
                var rawValue = Expression.Call(readerParam, getValueMethod, colIndex);

                // Logic ép kiểu Inline (không gọi hàm ngoài giúp đạt tốc độ tối đa)
                Expression castedValue;
                if (prop.PropertyType == typeof(bool))
                {
                    // Tự động convert Int16/Int32/String sang bool
                    var convertToBool = GetRequiredMethod(typeof(Convert), "ToBoolean", typeof(object));
                    castedValue = Expression.Call(convertToBool, Expression.Convert(rawValue, typeof(object)));
                }
                else if (prop.PropertyType == typeof(int) || prop.PropertyType == typeof(int?))
                {
                    var convertToInt = GetRequiredMethod(typeof(Convert), "ToInt32", typeof(object));
                    castedValue = Expression.Call(convertToInt, Expression.Convert(rawValue, typeof(object)));
                }
                else if (prop.PropertyType == typeof(float) || prop.PropertyType == typeof(float?))
                {
                    // Bổ sung nhánh này để xử lý an toàn cho float/float?
                    var convertToFloat = GetRequiredMethod(typeof(Convert), "ToSingle", typeof(object));
                    castedValue = Expression.Call(convertToFloat, Expression.Convert(rawValue, typeof(object)));
                }
                else if (prop.PropertyType == typeof(double) || prop.PropertyType == typeof(double?))
                {
                    // Tiện thể cho double luôn nếu cần
                    var convertToDouble = GetRequiredMethod(typeof(Convert), "ToDouble", typeof(object));
                    castedValue = Expression.Call(convertToDouble, Expression.Convert(rawValue, typeof(object)));
                }
                else
                {
                    // Ép kiểu trực tiếp vào property type
                    castedValue = Expression.Convert(rawValue, prop.PropertyType);
                }

                // Nếu DB là NULL thì truyền thẳng giá trị null (ép kiểu về prop.PropertyType để khớp kiểu), ngược lại dùng castedValue
                var valueOrDefault = Expression.Condition(
                    Expression.Or(isNegative, isDbNull),
                    Expression.Default(prop.PropertyType), // Nếu property là string hoặc int? thì Expression.Default tự động ra null
                    Expression.Convert(castedValue, prop.PropertyType) //Ép kiểu lần 2
                );
                var assign = Expression.Assign(Expression.Property(entity, prop), valueOrDefault);
                assignments.Add(
                    Expression.IfThen(
                        Expression.GreaterThanOrEqual(colIndex, Expression.Constant(0)),
                        CreateTryCatch(assign, prop.PropertyType, colName, prop.Name)
                    )
                );
            }

            assignments.Add(entity);
            return Expression.Lambda<Func<DbDataReader, TEntity>>(
                Expression.Block(new[] { entity }, assignments), readerParam).Compile();
        }

        /// <summary>
        /// Hàm ánh xạ dữ liệu có dùng _mapperCache
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="reader"></param>
        /// <param name="columnSignature"></param>
        /// <returns></returns>
        public static TEntity MapWithCache<TEntity>(this DbDataReader reader, string columnSignature = "")
        {
            if (string.IsNullOrWhiteSpace(columnSignature))
            {
                columnSignature = reader.GetColumnSignature();
            }
            var cacheKey = (typeof(TEntity), columnSignature);
            var func = (Func<DbDataReader, TEntity>)_mapperCache.GetOrAdd(cacheKey, t => reader.CompileMapper<TEntity>());
            return func(reader);
        }

        /// <summary>
        /// Hàm ánh xạ dữ liệu có sử dụng Reflection.
        /// Hàm này bỏ do Reflection chạy lại nhiều lần gây tốn chi phí, chậm và lag.
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="reader"></param>
        /// <returns></returns>
        /// <exception cref="InvalidCastException"></exception>
        public static TEntity MapWithReflection<TEntity>(this DbDataReader reader)
        {
            var entity = Activator.CreateInstance<TEntity>();
            var properties = typeof(TEntity).GetProperties();

            for (int i = 0; i < reader.FieldCount; i++)
            {
                string columnName = reader.GetName(i);
                object columnValue = reader.GetValue(i);

                // 1. Tìm thuộc tính tương ứng (không phân biệt chữ hoa/thường)
                var property = properties.FirstOrDefault(p => p.Name.Equals(columnName, StringComparison.OrdinalIgnoreCase));

                // 2. Chỉ xử lý nếu Property tồn tại và giá trị KHÔNG phải là DBNull
                if (property != null && columnValue != DBNull.Value)
                {
                    try
                    {
                        // Xác định kiểu đích (kiểu cơ sở nếu là Nullable<T>)
                        Type targetType = property.PropertyType;

                        // Nếu là kiểu Nullable<T>, lấy kiểu T cơ sở
                        if (targetType.IsGenericType && targetType.GetGenericTypeDefinition() == typeof(Nullable<>))
                        {
                            targetType = Nullable.GetUnderlyingType(targetType)!; // Lấy kiểu T (ví dụ: từ int? lấy int)
                        }

                        // 3. CHUYỂN ĐỔI KIỂU DỮ LIỆU
                        // Đảm bảo kiểu dữ liệu DB khớp với kiểu dữ liệu C# (ví dụ: decimal -> double)
                        object convertedValue = Convert.ChangeType(columnValue, targetType);

                        // 4. Gán giá trị
                        property.SetValue(entity, convertedValue);
                    }
                    catch (Exception ex)
                    {
                        // Rất quan trọng: Báo lỗi nếu việc chuyển đổi kiểu thất bại
                        throw new InvalidCastException($"Error mapping column '{columnName}' with value '{columnValue}' to property '{property.Name}' of type '{property.PropertyType}'. Conversion failed.", ex);
                    }
                }
            }
            return entity;
        }

    }
}
