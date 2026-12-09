using System.Dynamic;
using System.Reflection;

namespace Main.Extensions
{
    public static class MappingExtensions
    {
        public static List<dynamic> ToOnlyColumns<T>(this IEnumerable<T> source, List<string> keepColumns)
        {
            var result = new List<dynamic>();
            if (source == null) return result;

            // Lấy danh sách các PropertyInfo một lần duy nhất để tối ưu hiệu năng
            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                      .Where(p => keepColumns.Contains(p.Name, StringComparer.OrdinalIgnoreCase))
                                      .ToList();

            foreach (var item in source)
            {
                // ExpandoObject bản chất là một Dictionary<string, object>
                var expando = new ExpandoObject() as IDictionary<string, object>;

                foreach (var prop in properties)
                {
                    expando.Add(prop.Name, prop.GetValue(item)!);
                }

                result.Add(expando);
            }

            return result;
        }
    }
}
