using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Base.Utilities;
using Main.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FTSvnWeb.Api.Controllers.Auth
{

    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [ApiExplorerSettings(IgnoreApi = true)]
    [ApiGroup("APIFMS")]
    public class FmsSetUpController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _env;
        public FmsSetUpController(IWebHostEnvironment env, IConfiguration config)
        {
            _env = env;
            _config = config;
        }

        [Route("/page/fmssetup"), HttpGet, AllowAnonymous]
        [ApiExplorerSettings(IgnoreApi = true)]
        public IActionResult fmsSetup()
        {
            var rootPath = AppContext.BaseDirectory;
            var filePath = Path.Combine(rootPath, "Views", "fmsSetup.html");
            if (!System.IO.File.Exists(filePath))
            {
                filePath = Path.Combine(_env.ContentRootPath, "Views", "fmsSetup.html");
            }
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("Không tìm thấy fmsSetup");
            }

            if (string.IsNullOrEmpty(_config["FtsvnTenant:Client"]) || string.IsNullOrEmpty(_config["FtsvnTenant:Secret"]))
            {
                Response.Headers["Cache-Control"] = "no-store";
                return PhysicalFile(filePath, "text/html");
            }
            return Redirect("/");
        }

        [Route("/SetUpFms"), HttpPost, AllowAnonymous]
        [RequestSizeLimit(1024 * 1024)] // optional
        [ApiExplorerSettings(IgnoreApi = true)]
        public IActionResult SetUpFms([FromForm] string password, [FromForm] string account, [FromForm] string userPassword, [FromForm] string jwtSecurityKey)
        {
            // Chặn upload file
            if (Request.Form.Files.Count > 0)
            {
                return BadRequest("Không cho phép upload file");
            }
            //FTSVN@2026
            if (!"hnn9z6dFr7oF8JmBcm8YIw==".Equals(Functions.EncryptRfc2898(password), StringComparison.Ordinal))
            {
                return BadRequest("Yêu cầu nhập mật khẩu cấu hình");
            }

            if (string.IsNullOrWhiteSpace(account) || string.IsNullOrWhiteSpace(userPassword))
            {
                return BadRequest("Tài khoản/mật khẩu không được để trống");
            }

            if (string.IsNullOrWhiteSpace(jwtSecurityKey))
            {
                return BadRequest("JWT Security Key không được để trống");
            }

            FtsvnTenant tenant = new FtsvnTenant
            {
                Api = string.Empty,
                Client = account,
                Secret = userPassword,
                JwtSecurityKey = jwtSecurityKey
            };

            bool success = FmsConfigHelper.CreateFmsConfig(tenant, _env);
            if (!success)
            {
                return BadRequest("Lưu cấu hình thất bại");
            }

            _config["FtsvnTenant:Client"] = tenant.Client;
            _config["FtsvnTenant:Secret"] = tenant.Secret;
            _config["FtsvnTenant:JwtSecurityKey"] = tenant.JwtSecurityKey;

            return Ok();
        }
    }
}