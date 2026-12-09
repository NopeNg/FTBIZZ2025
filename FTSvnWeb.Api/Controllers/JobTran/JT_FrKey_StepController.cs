using FTSvn.Bussiness.Service.JobTran;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using FTSvnWeb.Api.Models.Sys;
using Main;
using Main.Dtos;
using Main.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Share.Auth;
using Share.Constants;
using Share.JobTran;
using System.Data;
using System.Data.Common;
using System.Dynamic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FTSvnWeb.Api.Controllers.JobTran
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    public class JT_FrKey_StepController : ObjectControllerBase
    {
        private readonly IJT_FrKey_StepService _obService;
        private readonly FTSMain _ftsMain;

        // Constructor Injection
        public JT_FrKey_StepController(FTSMain ftsMain, IJT_FrKey_StepService obService)
            : base(ftsMain)
        {
            _ftsMain = ftsMain;
            _obService = obService;
        }

        //GET: api/JT_FrKey_Step/GetNextStep
        [HttpGet("GetNextStep")]
        public async Task<IActionResult> GetNextStep()
        {
            Result? except = null;
            try
            {
                Dictionary<string, object>? parameters = new Dictionary<string, object>()
                {
                    { "frkeyStep", Request.ToText("frkeyStep") },
                    { "stepId", Request.ToText("stepId") }
                };
                PageView<NextStepDto> dataModel = await _obService.GetNextStepAsync(parameters);
                return Ok(dataModel);
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }

        [HttpGet("GetListStepById")]
        [Permission(ApiRoutes.JT_FrKey_Step.GetListStepById)]
        public async Task<IActionResult> GetNextStep(Guid id)
        {
            Result? except = null;
            try
            {
                List<FrKey_Step> listdata = await _obService.GetListStepByIdAsync(id);
                return Ok(JsonConvert.SerializeObject(listdata.HideName(false)));
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }

    }
}
