using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FTSvnWeb.Api.Attributes
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public class AllowFileAttribute : ActionFilterAttribute
    {
        private static readonly HashSet<string> AllowExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".gif", ".ico",
            ".doc", ".docx", ".dot", ".dotx", ".docm",
            ".xls", ".xlsx", ".xlt", ".xltx", ".xlsm", ".xlsb",
            ".ppt", ".pptx", ".pot", ".potx", ".pps", ".ppsx", ".pptm",
            ".pdf", ".rtf", ".zip", ".rar", ".7z"
        };

        private static readonly HashSet<string> AllowMimeTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            "image/jpeg", "image/png", "image/gif", "image/x-icon",
            "application/msword",
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            "application/vnd.ms-excel",
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "application/vnd.ms-powerpoint",
            "application/vnd.openxmlformats-officedocument.presentationml.presentation",
            "application/pdf", "application/rtf",
            "application/zip", "application/x-zip-compressed",
            "application/x-rar-compressed", "application/x-7z-compressed"
        };

        private static bool IsValidFile(IFormFile file, string ext)
        {
            var h = new byte[8];
            using var stream = file.OpenReadStream();
            stream.ReadExactly(h, 0, 8);

            return ext switch
            {
                ".jpg" or ".jpeg" => h[0] == 0xFF && h[1] == 0xD8,
                ".png" => h[0] == 0x89 && h[1] == 0x50,
                ".gif" => h[0] == 0x47 && h[1] == 0x49,
                ".ico" => h[0] == 0x00 && h[1] == 0x00,
                ".pdf" => h[0] == 0x25 && h[1] == 0x50,
                ".doc" or ".xls" or ".ppt"
                    or ".dot" or ".xlt" or ".pot" => h[0] == 0xD0 && h[1] == 0xCF,
                ".docx" or ".xlsx" or ".pptx" or ".docm" or ".xlsm"
                    or ".pptm" or ".dotx" or ".xltx" or ".potx"
                    or ".ppsx" or ".zip" => h[0] == 0x50 && h[1] == 0x4B,
                ".7z" => h[0] == 0x37 && h[1] == 0x7A,
                ".rar" => h[0] == 0x52 && h[1] == 0x61,
                ".rtf" => h[0] == 0x7B && h[1] == 0x5C,
                _ => false,
            };
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var request = context.HttpContext.Request;

            // Không phải POST => bỏ qua
            if (!request.Method.Equals("POST", StringComparison.OrdinalIgnoreCase))
                return;

            // Không có file => bỏ qua
            if (!request.HasFormContentType || request.Form.Files.Count == 0)
                return;

            foreach (var file in request.Form.Files)
            {
                if (file == null || file.Length == 0)
                    continue;

                // Kiểm tra MIME type
                var mimeType = file.ContentType?.ToLower();
                if (string.IsNullOrWhiteSpace(mimeType) || !AllowMimeTypes.Contains(mimeType))
                {
                    context.HttpContext.Response.StatusCode = 400;
                    context.Result = new ContentResult { Content = $"Loại tệp '{mimeType}' không hợp lệ." };
                    return;
                }

                // Kiểm tra extension
                var ext = Path.GetExtension(file.FileName);
                if (string.IsNullOrWhiteSpace(ext) || !AllowExtensions.Contains(ext))
                {
                    var msg = string.IsNullOrWhiteSpace(ext)
                        ? $"Tệp '{file.FileName}' không tìm thấy đuôi file."
                        : $"Tệp '{file.FileName}' không được phép upload: {ext}";
                    context.HttpContext.Response.StatusCode = 400;
                    context.Result = new ContentResult { Content = msg };
                    return;
                }

                // Kiểm tra magic bytes
                if (!IsValidFile(file, ext))
                {
                    context.HttpContext.Response.StatusCode = 400;
                    context.Result = new ContentResult { Content = $"Nội dung file '{ext}' không hợp lệ." };
                    return;
                }
            }

            base.OnActionExecuting(context);
        }
    }
}