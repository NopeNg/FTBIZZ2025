using FTSvn.Bussiness.Cache;
using FTSvn.Bussiness.Service.Hrm.Sys;
using FTSvn.Bussiness.Service.Sys;
using FTSvnWeb.Api.Attributes;
using Main;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Share.Auth;
using Share.Constants;
using System.Collections.Concurrent;

namespace FTSvnWeb.Api.Controllers.Sys
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("SEC")]
    public class SysTranslateController : ControllerBase
    {
        private readonly ISys_TranslateService _translateService;
        public SysTranslateController(ISys_TranslateService translateService)
        {
            _translateService = translateService;
        }

        [HttpGet("GetForm")]
        public async Task<IActionResult> GetForm(string formId)
        {
            Result? except = null;
            try
            {
                ConcurrentDictionary<string, string> result = _translateService.GetTranslateByForm(formId);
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
