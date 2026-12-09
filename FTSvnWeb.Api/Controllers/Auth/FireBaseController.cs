using FTSvn.Bussiness.Service.Auth;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using FTSvnWeb.Api.Models.Account;
using FTSvnWeb.Api.Models.Sys;
using Main;
using Main.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace FTSvnWeb.Api.Controllers.Auth
{
    using Main.Dtos;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Newtonsoft.Json;
    using Share.Auth;
    using System.Reflection.PortableExecutable;

    namespace FTSvnWeb.Api.Controllers.Sys
    {
        [Authorize]
        [ApiController]
        [Route("api/[controller]")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public class FireBaseController : ControllerBase
        {
            private readonly IConfiguration _config;
            private readonly IWebHostEnvironment _env;
            public FireBaseController(IWebHostEnvironment env, IConfiguration config)
            {
                _env = env;
                _config = config;
            }

           
            [Route("/page/firebase"), HttpGet, AllowAnonymous]
            [ApiExplorerSettings(IgnoreApi = true)]
            public IActionResult firebase()
            {
                var rootPath = AppContext.BaseDirectory;
                var filePath = Path.Combine(rootPath, "Views", "firebase.html");
                if (!System.IO.File.Exists(filePath))
                {
                    filePath = Path.Combine(_env.ContentRootPath, "Views", "firebase.html");
                }
                if (!System.IO.File.Exists(filePath))
                {
                    return NotFound("Không tìm thấy firebase");
                }
                if (string.IsNullOrEmpty(_config["firebaseAdmin"]))
                {
                    return PhysicalFile(filePath, "text/html");
                }
                return Redirect("/");
            }


            [Route("/SubmitConfig"), HttpPost]
            [RequestSizeLimit(1024 * 1024)] // optional
            [ApiExplorerSettings(IgnoreApi = true)]
            public IActionResult SubmitConfig([FromForm] string password, [FromForm] string project_number, [FromForm] string jsonContent)
            {
                // Chặn upload file
                if (Request.Form.Files.Count > 0)
                {
                    return BadRequest("Không cho phép upload file");
                }
                if(!"wOPF8iYJhwzrnBokZV1M/g==".Equals(Functions.EncryptRfc2898(password), StringComparison.Ordinal))
                {
                    return BadRequest("Yêu cầu nhập mật khẩu cấu hình");
                }
                if (string.IsNullOrWhiteSpace(jsonContent))
                {
                    return BadRequest("dữ liệu bị trống");
                }
                try
                {
                    JsonDocument.Parse(jsonContent);
                    FireBase_Admin fireBaseAdmin = JsonConvert.DeserializeObject<FireBase_Admin>(jsonContent) ?? new();
                    fireBaseAdmin.project_number = project_number;
                    jsonContent = JsonConvert.SerializeObject(fireBaseAdmin);
                }
                catch
                {
                    return BadRequest("Invalid JSON");
                }
                string FireBaseAdmin = Functions.EncryptRfc2898(jsonContent);
                int length = FireBaseAdmin.Length;
                return Ok();
            }

            
        }
    }

}
