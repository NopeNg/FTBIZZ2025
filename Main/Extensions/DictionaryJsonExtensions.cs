using System.Text.Json;
namespace Main.Extensions
{

    public static class DictionaryJsonExtensions
    {
        public static Dictionary<string, object> ToPlainObject(
            this Dictionary<string, object> source)
        {
            var result = new Dictionary<string, object>(source.Count);

            foreach (var (key, value) in source)
            {
                if (value is JsonElement je)
                {
                    var obj = je.ToPlainObject();
                    if (obj != null)
                        result[key] = obj;
                }
                else if (value != null)
                {
                    result[key] = value;
                }
            }

            return result;
        }

        public static object? ToPlainObject(this JsonElement element)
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
                    .ToDictionary(p => p.Name, p => p.Value.ToPlainObject()),
                JsonValueKind.Array => element.EnumerateArray()
                    .Select(e => e.ToPlainObject())
                    .ToList(),
                _ => null
            };
        }
    }
}
