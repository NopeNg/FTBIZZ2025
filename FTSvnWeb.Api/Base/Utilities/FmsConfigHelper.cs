using Main.Utilities;
namespace FTSvnWeb.Api.Base.Utilities
{
    public class FmsConfigHelper
    {
        private static string filename = "Fmsconfig.db";

        public static bool CreateFmsConfig(FtsvnTenant Tenant, IWebHostEnvironment env)
        {
            try
            {
                string path = Path.Combine(env.ContentRootPath, "App_Data", filename);

                string? directoryPath = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(directoryPath) && !Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                // 1. Nếu tồn tại file cũ thì xóa sạch đi
                if (File.Exists(path))
                {
                    File.Delete(path);
                }

                // 2. Tạo một đối tượng dữ liệu mới tinh theo thông tin vừa nhập
                Functions.EncryptConfigToFile(Tenant, path);
            }
            catch
            {
                return false;
            }
            return true;
        }

        public static void RunConfiguration(WebApplicationBuilder builder)
        {
            if (!string.IsNullOrEmpty(builder.Configuration["FtsvnTenant:Client"]) &&
                !string.IsNullOrEmpty(builder.Configuration["FtsvnTenant:Secret"]) &&
                !string.IsNullOrEmpty(builder.Configuration["FtsvnTenant:JwtSecurityKey"]))
            {
                return;
            }

            string secureFilePath = Path.Combine(builder.Environment.ContentRootPath, "App_Data", filename);
            string? directoryPath = Path.GetDirectoryName(secureFilePath);
            if (!string.IsNullOrEmpty(directoryPath) && !Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            if (File.Exists(secureFilePath))
            {
                try
                {
                    FtsvnTenant ftsConfig = Functions.DecryptConfigFromFile(secureFilePath);

                    if (string.IsNullOrEmpty(builder.Configuration["FtsvnTenant:Client"]))
                    {
                        builder.Configuration["FtsvnTenant:Client"] = ftsConfig?.Client ?? string.Empty;
                    }
                    if (string.IsNullOrEmpty(builder.Configuration["FtsvnTenant:Secret"]))
                    {
                        builder.Configuration["FtsvnTenant:Secret"] = ftsConfig?.Secret ?? string.Empty;
                    }
                    if (string.IsNullOrEmpty(builder.Configuration["FtsvnTenant:JwtSecurityKey"]))
                    {
                        builder.Configuration["FtsvnTenant:JwtSecurityKey"] = ftsConfig?.JwtSecurityKey ?? string.Empty;
                    }

                    return;
                }
                catch
                {
                    // File lỗi, giải mã lỗi... nhảy xuống phần gán rỗng kệ nó
                }
            }

            if (string.IsNullOrEmpty(builder.Configuration["FtsvnTenant:Client"]))
            {
                builder.Configuration["FtsvnTenant:Client"] = string.Empty;
            }
            if (string.IsNullOrEmpty(builder.Configuration["FtsvnTenant:Secret"]))
            {
                builder.Configuration["FtsvnTenant:Secret"] = string.Empty;
            }
            if (string.IsNullOrEmpty(builder.Configuration["FtsvnTenant:JwtSecurityKey"]))
            {
                builder.Configuration["FtsvnTenant:JwtSecurityKey"] = string.Empty;
            }
        }

    }
}