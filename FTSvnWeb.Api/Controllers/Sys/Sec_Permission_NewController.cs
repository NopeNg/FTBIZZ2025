using FTSvn.Bussiness.Service.Hrm.Sys;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using FTSvnWeb.Api.Models.Sys;
using Main;
using Main.Dtos;
using Main.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Share.Auth;
using Share.Sys;

namespace FTSvnWeb.Api.Controllers.Hr.Sys
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    public class Sec_Permission_NewController : ObjectControllerBase
    {
        private readonly ISec_Permission_NewService _obService;

        public Sec_Permission_NewController(FTSMain ftsMain, ISec_Permission_NewService obService)
            : base(ftsMain)
        {
            _obService = obService;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                Dictionary<string, object> parameters = new()
                {
                    { "Filter", Request.ToText("Filter") },
                    { "Skip", Request.ToInt32("Skip") },
                    { "Take", Request.ToInt32("Take") },
                    { "idlist", Request.ToText("idlist") },
                };

                PageView<Sec_Permission_NewModel> dataModel = Request.ToInt32("Skip") == 0 && Request.ToInt32("Take") == 0
                    ? await _obService.GetAllData<Sec_Permission_NewModel>(parameters)
                    : await _obService.GetAllPaging<Sec_Permission_NewModel>(parameters);

                return Ok(dataModel);
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        [HttpGet("Getlist")]
        public async Task<IActionResult> Getlist()
        {
            try
            {
                Dictionary<string, object> parameters = new()
                {
                    { "Filter", Request.ToText("Filter") },
                    { "Skip", Request.ToInt32("Skip") },
                    { "Take", Request.ToInt32("Take") },
                    { "Value", Request.ToText("Value") },
                };

                PageView<Sec_Permission_NewModel> dataModel = Request.ToInt32("Skip") == 0 && Request.ToInt32("Take") == 0
                    ? await _obService.GetAllItems<Sec_Permission_NewModel>(parameters)
                    : await _obService.GetPagingItems<Sec_Permission_NewModel>(parameters);

                return Ok(dataModel);
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }
    }
}