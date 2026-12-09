using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FTSvnWeb.Api.Controllers.Sys
{
    [Route("")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class HomeController : ControllerBase
    {
        private readonly IConfiguration _config;
        public HomeController(IWebHostEnvironment env, IConfiguration config)
        {
            _env = env;
            _config = config;
        }

        private readonly IWebHostEnvironment _env;

        [Route(""), HttpGet, AllowAnonymous]
        [ApiExplorerSettings(IgnoreApi = true)]
        public IActionResult Index()
        {
            //var filePath = Path.Combine(_env.ContentRootPath,"Views", "index.html");

            //if (!System.IO.File.Exists(filePath))
            //{
            //    return NotFound("Không tìm thấy file index.html cấu hình trong wwwroot.");
            //}

            //// Trả file về trình duyệt dưới dạng file HTML
            //return PhysicalFile(filePath, "text/html");
            var enableSwagger = _env.IsDevelopment() || _config.GetValue<bool>("Swagger:Enabled");
            if (enableSwagger)
                return Redirect("~/swagger");
            else
                return Content(HomeStatusPage.Render(_config["ApiNameGroup"]), "text/html; charset=utf-8");

        }
    }
}
