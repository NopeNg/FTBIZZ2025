using Share.Constants;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Reflection;
namespace Share.Permission
{
    public static class PermissionScanner
    {
        // Dùng ConcurrentDictionary để an toàn tuyệt đối trong môi trường đa luồng
        public static ConcurrentDictionary<string, string> AvailablePermissions { get; private set; } = new(StringComparer.OrdinalIgnoreCase);
        public static ConcurrentDictionary<string, string> ReverseMap { get; private set; } = new(StringComparer.OrdinalIgnoreCase);
        public static ConcurrentDictionary<string, PermissionMetadata> PermissionMap { get; private set; } = new(StringComparer.OrdinalIgnoreCase);
        public static void ScanAndInitialize(IEnumerable<string>? whitelist = default)
        {
            var routeClasses = typeof(ApiRoutes).GetNestedTypes();

            foreach (var routeClass in routeClasses)
            {
                // Kiểm tra whitelist: Nếu có whitelist và class không nằm trong đó thì bỏ qua
                if (whitelist != null && whitelist.Count() > 0 && !whitelist.Contains(routeClass.Name))
                {
                    continue;
                }

                var classAttr = routeClass.GetCustomAttribute<DescriptionAttribute>();
                string groupDesc = classAttr?.Description ?? routeClass.Name;

                var fields = routeClass.GetFields(BindingFlags.Public | BindingFlags.Static);
                foreach (var field in fields)
                {
                    string key = $"{routeClass.Name}.{field.Name}";
                    string value = field.GetValue(null)?.ToString() ?? string.Empty;
                    var fieldAttr = field.GetCustomAttribute<DescriptionAttribute>();

                    if (!string.IsNullOrEmpty(value))
                    {
                        AvailablePermissions[key] = value;
                        ReverseMap[value] = key;
                        PermissionMap[key] = new PermissionMetadata
                        {
                            GroupDescription = groupDesc,
                            PerDescription = fieldAttr?.Description ?? "Chưa có mô tả",
                            Route = field.GetValue(null)?.ToString() ?? string.Empty
                        };
                    }
                }
            }
        }

        public static bool IsValid(string permissionKey) => AvailablePermissions.ContainsKey(permissionKey);

        public static string GetKeyFromRoute(string route) => ReverseMap.TryGetValue(route, out var key) ? key : string.Empty;
    }
}
