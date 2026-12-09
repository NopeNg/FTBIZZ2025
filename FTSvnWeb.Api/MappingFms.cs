using FTSvn.Bussiness.Fms;

namespace FTSvnWeb.Api
{
    public class MappingFms
    {
        public static void Register(IServiceCollection services)
        {
            // Đăng ký Service điều phối
            services.AddScoped<IFmsService, FmsService>();
            // Đăng ký các Handler (Chỉ cần thêm dòng này khi có nghiệp vụ mới)
            services.AddScoped<IFmsHandler, PayslipFmsHandler>();
        }
    }
}
