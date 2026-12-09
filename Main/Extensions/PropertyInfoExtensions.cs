using System.Data;
using System.Reflection;

public static class PropertyInfoExtensions
{
    private static readonly Dictionary<Type, DbType> TypeMap = new()
    {
        { typeof(byte), DbType.Byte },
        { typeof(sbyte), DbType.SByte },
        { typeof(short), DbType.Int16 },
        { typeof(ushort), DbType.UInt16 },
        { typeof(int), DbType.Int32 },
        { typeof(uint), DbType.UInt32 },
        { typeof(long), DbType.Int64 },
        { typeof(ulong), DbType.UInt64 },
        { typeof(float), DbType.Single },
        { typeof(double), DbType.Double },
        { typeof(decimal), DbType.Decimal },
        { typeof(bool), DbType.Boolean },
        { typeof(string), DbType.String },
        { typeof(char), DbType.StringFixedLength },
        { typeof(Guid), DbType.Guid },
        { typeof(DateTime), DbType.DateTime },
        { typeof(DateTimeOffset), DbType.DateTimeOffset },
        { typeof(byte[]), DbType.Binary },
        { typeof(object), DbType.Object }
    };

    public static DbType GetDbType(this PropertyInfo propertyInfo)
    {
        var type = propertyInfo.PropertyType;

        // Xử lý Nullable<T> (ví dụ: int?, Guid?)
        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
        {
            type = Nullable.GetUnderlyingType(type)!;
        }

        return TypeMap.TryGetValue(type, out var dbType) ? dbType : DbType.String;
    }
}