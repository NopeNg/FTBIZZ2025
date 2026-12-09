using Azure.Core;
using FTSvn.Bussiness.Service;
using FTSvn.Bussiness.Service.Sys;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Models.Sys;
using Main;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Share.Auth;
using static System.Runtime.InteropServices.JavaScript.JSType;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace FTSvnWeb.Api.Controllers.Sys
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    public class Fcm_User_DeviceController : ControllerBase
    {
        private readonly FTSMain _ftsMain;

        // Constructor Injection
        public Fcm_User_DeviceController(FTSMain ftsMain)
        {
            _ftsMain = ftsMain;
        }

        // POST: api/Fcm_User_Device/SavesToken
        [HttpPost("SavesToken")]
        public Task<IActionResult> SavesToken(string token, string employee_id)
        {
            Result? except = null;
            try
            {
                Fcm_User_Device.SaveToken(_ftsMain, token, employee_id);
                except = new Result(0, "Lưu token thành công");
            }
            catch (Exception ex) { 
                except = new Result(ex);
                return Task.FromResult<IActionResult>(BadRequest(except));
            }
            return Task.FromResult<IActionResult>(Ok(except));
        }
    }
}
