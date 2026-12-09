using Azure.Core;
using FTSvn.Bussiness.Cache;
using FTSvn.Bussiness.Service;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Models.Sys;
using Main;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Share.Auth;
using Share.Constants;
using System.Collections.Concurrent;
using System.Data;
using System.Data.Common;
using static System.Runtime.InteropServices.JavaScript.JSType;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace FTSvnWeb.Api.Controllers.Sys
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("SEC")]
    public class SystemVarController : ControllerBase
    {
        private readonly FTSMain _ftsMain;
        // Constructor Injection
        public SystemVarController(FTSMain ftsMain)
        {
            _ftsMain = ftsMain;
        }

        // POST: api/SystemVar/Get
        [HttpGet]
        public Task<IActionResult> Get()
        {
            Result? except = null;
            try
            {
                var data = SystemVarCache.GetSystemVar();
                except = new Result(0, "MSG_SUCCESS", JsonConvert.SerializeObject(data));
            }
            catch (Exception ex) { 
                except = new Result(ex);
                return Task.FromResult<IActionResult>(BadRequest(except));
            }
            return Task.FromResult<IActionResult>(Ok(except));
        }

        [HttpGet, Route("GetMobileVars")]
        public async Task<IActionResult> GetMobileVars()
        {
            Result? except = null;
            try
            {
                ConcurrentDictionary<string, object> result = await SystemVarCache.GetByHashSet(SystemVarStatic.sysMobileVars);
                except = new Result(0, "MSG_SUCCESS", JsonConvert.SerializeObject(result));
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
            return Ok(except);
        }

    }
}
