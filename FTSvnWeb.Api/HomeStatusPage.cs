using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
namespace FTSvnWeb.Api
{
    internal static class HomeStatusPage
    {
        public static string Render(string? serviceName)
        {
            var name = string.IsNullOrWhiteSpace(serviceName) ? "Web API Service" : serviceName;
            return $$"""
            <!DOCTYPE html>
            <html lang="vi">
            <head>
                <meta charset="utf-8" />
                <meta name="viewport" content="width=device-width, initial-scale=1" />
                <title>{{name}}</title>
                <style>
                    body{font-family:system-ui,-apple-system,sans-serif;background:#0f172a;color:#f8fafc;display:grid;place-items:center;height:100vh;margin:0}
                    .card{background:#1e293b;border:1px solid #334155;border-radius:12px;padding:32px 40px;text-align:center}
                    .badge{display:inline-block;background:#065f46;color:#34d399;font-weight:600;font-size:13px;padding:4px 12px;border-radius:999px;margin-bottom:12px}
                    h1{font-size:20px;margin:0 0 8px}
                    p{color:#94a3b8;font-size:14px;margin:0}
                </style>
            </head>
            <body>
                <div class="card">
                    <div class="badge">● ONLINE</div>
                    <h1>{{name}}</h1>
                    <p>Hệ thống đang hoạt động. Tài liệu API đã được tắt trên môi trường này.</p>
                </div>
            </body>
            </html>
            """;
        }
    }
}
