using FTSvn.Bussiness.Service.Hrm.Leave;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using FTSvnWeb.Api.Models.Sys;
using Main;
using Main.Dtos;
using Main.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using Share.Auth;
using Share.Hrm.Leave;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace FTSvnWeb.Api.Controllers.Hrm.Hr.Leave
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    public class Dm_Hr_Leave_ReasonController : ObjectControllerBase
    {
        private readonly IDm_Hr_Leave_ReasonService _obService;
        private readonly FTSMain _ftsMain;

        // Constructor Injection
        public Dm_Hr_Leave_ReasonController(FTSMain ftsMain, IDm_Hr_Leave_ReasonService obService) 
            : base(ftsMain)
        {
            _ftsMain = ftsMain;
            _obService = obService;
        }

        //GET: api/Hr_Leave/Get
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            Result? except = null;
            try
            {
                int Skip = Request.ToInt32("Skip");
                int Take = Request.ToInt32("Take");
                string idlist = Request.ToText("idlist");
                PageView<Dm_Hr_Leave_ReasonModel> dataModel = new();
                Dictionary<string, object>? parameters = new Dictionary<string, object>()
                {
                    { "Filter", Request.ToText("Filter") },
                    { "Skip", Request.ToInt32("Skip") },
                    { "Take", Request.ToInt32("Take") },
                    { "idlist", idlist },
                    { "IsWeb", Request.ToBoolean("IsWeb") },
                };
                if (Skip == 0 && Take == 0)
                {
                    dataModel = await _obService.GetAllData<Dm_Hr_Leave_ReasonModel>(parameters);
                }
                else
                {
                    dataModel = await _obService.GetAllPaging<Dm_Hr_Leave_ReasonModel>(parameters);
                }
                return Ok(dataModel);
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }

        [HttpGet("Getlist")]
        public async Task<IActionResult> Getlist()
        {
            Result? except = null;
            try
            {
                int Skip = Request.ToInt32("Skip");
                int Take = Request.ToInt32("Take");
                string Value = Request.ToText("Value");
                PageView<Dm_Hr_Leave_ReasonModel> dataModel = new();
                Dictionary<string, object>? parameters = new Dictionary<string, object>()
                {
                    { "Filter", Request.ToText("Filter") },
                    { "Skip", Request.ToInt32("Skip") },
                    { "Take", Request.ToInt32("Take") },
                    { "Value", Value },
                    { "IsWeb", Request.ToBoolean("IsWeb") },
                };
                if (Skip == 0 && Take == 0)
                {
                    dataModel = await _obService.GetAllItems<Dm_Hr_Leave_ReasonModel>(parameters);
                }
                else
                {
                    dataModel = await _obService.GetPagingItems<Dm_Hr_Leave_ReasonModel>(parameters);
                }
                return Ok(dataModel);
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }

    }
}
