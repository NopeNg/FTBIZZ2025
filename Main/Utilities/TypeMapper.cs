using System.Data;
namespace Main.Utilities
{
    public static class TypeMapper
    {
        public static DbType GetDbType(Type type)
        {
            Type underlyingType = Nullable.GetUnderlyingType(type) ?? type;

            return underlyingType switch
            {
                Type t when t == typeof(string) => DbType.String,
                Type t when t == typeof(int) => DbType.Int32,
                Type t when t == typeof(long) => DbType.Int64,
                Type t when t == typeof(bool) => DbType.Boolean,
                Type t when t == typeof(DateTime) => DbType.DateTime,
                Type t when t == typeof(decimal) => DbType.Decimal,
                Type t when t == typeof(double) => DbType.Double,
                Type t when t == typeof(float) => DbType.Single,
                Type t when t == typeof(Guid) => DbType.Guid,
                Type t when t == typeof(byte[]) => DbType.Binary,
                Type t when t == typeof(short) => DbType.Int16,
                Type t when t == typeof(byte) => DbType.Byte,
                Type t when t.IsEnum => DbType.Int32,
                _ => DbType.Object
            };
        }
    }
}
