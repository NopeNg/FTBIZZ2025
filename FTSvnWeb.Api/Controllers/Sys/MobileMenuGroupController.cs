using FTSvn.Bussiness.Service.Sys;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Models.Sys;
using Main;
using Main.Dtos;
using Main.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Share;
using Share.Auth;
using Share.Mobile;

namespace FTSvnWeb.Api.Controllers.Sys
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    public class MobileMenuGroupController : ObjectControllerBase
    {
        private readonly IMobileMenuGroupService _obService;

        public MobileMenuGroupController(FTSMain ftsMain, IMobileMenuGroupService obService)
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

                PageView<MobileMenuGroupModel> dataModel = Request.ToInt32("Skip") == 0 && Request.ToInt32("Take") == 0
                    ? await _obService.GetAllData<MobileMenuGroupModel>(parameters)
                    : await _obService.GetAllPaging<MobileMenuGroupModel>(parameters);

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

                PageView<MobileMenuGroupModel> dataModel = Request.ToInt32("Skip") == 0 && Request.ToInt32("Take") == 0
                    ? await _obService.GetAllItems<MobileMenuGroupModel>(parameters)
                    : await _obService.GetPagingItems<MobileMenuGroupModel>(parameters);

                return Ok(dataModel);
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }
    }
}