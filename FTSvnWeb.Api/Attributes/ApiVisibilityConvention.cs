using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace FTSvnWeb.Api.Attributes
{
    public class ApiVisibilityConvention : IApplicationModelConvention
    {
        private readonly List<string> _activeModes;

        public ApiVisibilityConvention(IConfiguration configuration)
        {
            // Đọc giá trị "Mobile" hoặc "ERP" từ file cấu hình ra
            var modeString = configuration["ApiRouteMode"] ?? "All";
            _activeModes = modeString.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                     .Select(m => m.Trim())
                                     .ToList();
        }

        public void Apply(ApplicationModel application)
        {
            if (_activeModes.Contains("All", StringComparer.OrdinalIgnoreCase))
            {
                return;
            }

            foreach (var controller in application.Controllers)
            {
                var assignedGroups = controller.Attributes
                    .OfType<ApiGroupAttribute>()
                    .Select(attr => attr.GroupName)
                    .ToList();

                if (assignedGroups.Count > 0)
                {
                    bool isMatch = assignedGroups.Any(g => _activeModes.Contains(g, StringComparer.OrdinalIgnoreCase));

                    // Nếu KHÔNG TRÙNG KHỚP nhóm (Ví dụ: Đang bật Mobile mà thằng này thuộc ERP)
                    if (!isMatch)
                    {
                        // BÀI ĐỘC: Không clear Selectors nữa mà xóa sạch Actions bên trong
                        controller.Actions.Clear();

                        // Ẩn hoàn toàn khỏi Swagger Explorer
                        controller.ApiExplorer.IsVisible = false;
                    }
                    else
                    {
                        controller.ApiExplorer.IsVisible = true;
                    }
                }
                else
                {
                    // API dùng chung không gắn thẻ -> Giữ nguyên để chạy
                    controller.ApiExplorer.IsVisible = true;
                }
            }
        }

    }
}
