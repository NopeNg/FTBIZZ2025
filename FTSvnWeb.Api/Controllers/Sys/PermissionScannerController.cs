using FTSvnWeb.Api.Attributes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Share.Auth;
using Share.Permission;

namespace FTSvnWeb.Api.Controllers.Sys
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    public class PermissionScannerController : ControllerBase
    {
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            try
            {
                var result = PermissionScanner.PermissionMap
                    .Select(kvp => new Dictionary<string, string>
                    {
                        { "GROUPDESCRIPTION", kvp.Value.GroupDescription },
                        { "PERDESCRIPTION", kvp.Value.PerDescription },
                        { "ROUTE", kvp.Value.Route }
                    })
                    .ToList();

                return Ok(new Result(0, "MSG_SUCCESS", result));

            }
            catch (Exception ex)
            {
                return BadRequest(new Result(2, ex.Message));
            }
        }
    }
}
