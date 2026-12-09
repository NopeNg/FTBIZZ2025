using Main.Utilities;

namespace FTSvnWeb.Server.Base.Utilities
{
    public class ConfigurationHelper
    {
        private static string filename = "config.db";
        public static bool CreateTenant(FtsvnTenant Tenant, IWebHostEnvironment Env)
        {
            try
            {
                string path = Path.Combine(Env.ContentRootPath, "App_Data", "config.db");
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
            // 1. Chạy kiểm tra debug trước
            Functions.IgnoreDebug();
            
            if (!string.IsNullOrEmpty(builder.Configuration["FtsvnTenant:Api"]) && 
                !string.IsNullOrEmpty(builder.Configuration["FtsvnTenant:Client"]) &&
                !string.IsNullOrEmpty(builder.Configuration["FtsvnTenant:Secret"]))
            {
                return;
            }

            // 2. Định nghĩa các tham số file
            string secureFilePath = Path.Combine(builder.Environment.ContentRootPath, "App_Data", filename);
            // 2. Kiểm tra và tự động tạo thư mục App_Data nếu chưa tồn tại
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

                    // Nếu đọc file ra thành công, kiểm tra từng key rỗng thì gán dữ liệu vào
                    if (string.IsNullOrEmpty(builder.Configuration["FtsvnTenant:Api"]))
                    {
                        builder.Configuration["FtsvnTenant:Api"] = ftsConfig?.Api ?? string.Empty;
                    }
                    if (string.IsNullOrEmpty(builder.Configuration["FtsvnTenant:Client"]))
                    {
                        builder.Configuration["FtsvnTenant:Client"] = ftsConfig?.Client ?? string.Empty;
                    }

                    if (string.IsNullOrEmpty(builder.Configuration["FtsvnTenant:Secret"]))
                    {
                        builder.Configuration["FtsvnTenant:Secret"] = ftsConfig?.Secret ?? string.Empty;
                    }

                    return; // Đọc xong thành công thì thoát hàm
                }
                catch
                {
                    // Nếu file bị lỗi, lỗi giải mã... nhảy xuống phần catch xử lý gán rỗng kệ nó
                }
            }

            // 3 NẾU FILE KHÔNG TỒN TẠI HOẶC NULL HOẶC STRING.EMPTY HOẶC BỊ LỖI => GÁN NÓ RỖNG KỆ NÓ
            if (string.IsNullOrEmpty(builder.Configuration["FtsvnTenant:Api"]))
            {
                builder.Configuration["FtsvnTenant:Api"] = string.Empty;
            }

            if (string.IsNullOrEmpty(builder.Configuration["FtsvnTenant:Client"]))
            {
                builder.Configuration["FtsvnTenant:Client"] = string.Empty;
            }

            if (string.IsNullOrEmpty(builder.Configuration["FtsvnTenant:Secret"]))
            {
                builder.Configuration["FtsvnTenant:Secret"] = string.Empty;
            }
        }
    }
}
