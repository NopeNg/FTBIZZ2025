using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Linq;
namespace FTSvnWeb.Api.Attributes
{
    public class SwaggerUniquePathFilter : IDocumentFilter
    {
        public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
        {
            var newPaths = new OpenApiPaths();

            // Duyệt qua tất cả các API thực tế mà .NET quét được (đã qua bộ lọc ẩn ApiGroup của bạn)
            var apiGroups = context.ApiDescriptions.GroupBy(api => api.RelativePath);

            foreach (var group in apiGroups)
            {
                // Nếu chỉ có 1 hàm đơn lẻ, giữ nguyên đường dẫn gốc
                if (group.Count() == 1)
                {
                    var api = group.First();
                    var originalPath = $"/{api.RelativePath}";

                    // Lấy cấu hình path gốc từ Swagger nếu có
                    var pathItem = swaggerDoc.Paths.FirstOrDefault(p => p.Key.Equals(originalPath, StringComparison.OrdinalIgnoreCase)).Value;
                    if (pathItem != null && !newPaths.ContainsKey(originalPath))
                    {
                        newPaths.Add(originalPath, pathItem);
                    }
                    else if (pathItem == null)
                    {
                        // Nếu swagger chưa nhận diện được, lấy trực tiếp từ cây gốc
                        var rawPath = swaggerDoc.Paths.ContainsKey($"/{group.Key}") ? swaggerDoc.Paths[$"/{group.Key}"] : null;
                        if (rawPath != null) newPaths.Add(originalPath, rawPath);
                    }
                }
                else
                {
                    // ĐÂY RỒI! Nếu phát hiện từ 2 thằng trở lên trùng chung cái Path hiển thị (Ví dụ: "GetAll")
                    foreach (var apiDesc in group)
                    {
                        if (apiDesc.ActionDescriptor.RouteValues.TryGetValue("controller", out var controllerName))
                        {
                            // ÉP THẰNG SWAGGER PHẢI LIỆT KÊ TƯỜNG MINH: api/TênController/TênHàm
                            var actionName = apiDesc.ActionDescriptor.RouteValues["action"];
                            var forcedPath = $"/api/{controllerName}/{actionName}";
                            // Tìm cụm cấu hình gốc của endpoint trùng này để bê sang đường dẫn mới
                            var commonPath = string.IsNullOrEmpty(group.Key) ? null : swaggerDoc.Paths.FirstOrDefault(p => p.Key.EndsWith(group.Key, StringComparison.OrdinalIgnoreCase)).Value;
                            if (commonPath != null && !newPaths.ContainsKey(forcedPath))
                            {
                                newPaths.Add(forcedPath, commonPath);
                            }
                        }
                    }
                }
            }

            // Đè toàn bộ danh sách đường dẫn mới đã phân tách rõ ràng vào Swagger
            swaggerDoc.Paths = newPaths;
        }
    }
}
