using FTSvn.Bussiness.Service.JobTran;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using Main;
using Main.Dtos;
using Main.Extensions;
using Main.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Share.Auth;
using Share.Mobile;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using static Share.Constants.ApiRoutes;

namespace FTSvnWeb.Api.Controllers.Mobile
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("SEC")]
    public class MobileMenuController : ObjectControllerBase
    {
        private readonly IMobileMenuService _obService;
        private readonly FTSMain _ftsMain;

        public MobileMenuController(FTSMain ftsMain, IMobileMenuService obService)
            : base(ftsMain)
        {
            _ftsMain = ftsMain;
            _obService = obService;
        }

        // GET: api/MobileMenu/GetAll
        [HttpPost("GetAll")]
        [Permission(MobileMenu.Read)]
        public async Task<IActionResult> GetAll([FromBody] GridRequest request)
        {
            Result? except = null;
            try
            {
                var parameters = new Dictionary<string, object>()
                {
                    { "Skip",  Request.ToInt32("Skip") },
                    { "Take",  Request.ToInt32("Take") },
                    { "Filter", Request.ToText("Filter") },
                };

                PageView<MobileMenuModel> result = await _obService.GetAllPaging<MobileMenuModel>(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }

        // POST: api/MobileMenu/NewRows
        [HttpPost("NewRows")]
        [Permission(MobileMenu.AddNew)]
        public override async Task<IActionResult> NewRows([FromBody] Dictionary<string, object> parameters)
        {
            try
            {
                List<MobileMenuModel> data = await _obService.NewRows<MobileMenuModel>(parameters?.ToPlainObject());
                return Ok(data);
            }
            catch (Exception ex) { return BadRequest(new Result(ex)); }
        }
        [HttpPost("Create")]
        [Permission(MobileMenu.Create)]
        public async Task<IActionResult> Create([FromBody] JsonElement json)
        {
            try
            {
                MobileMenuModel? model = json.GetModel<MobileMenuModel>("Data");
                int result = await _obService.Create<MobileMenuModel>(model);
                return Ok(new Result(0, "MSG_SUCCESS", result.ToString()));
            }
            catch (Exception ex) { 
                return BadRequest(new Result(ex)); 
            }
        }

        // POST: api/MobileMenu/Update
        [HttpPost("Update")]
        [Permission(MobileMenu.Update)]
        public async Task<IActionResult> Update([FromBody] JsonElement json)
        {
            try
            {
                MobileMenuModel? model = json.GetModel<MobileMenuModel>("Data");
                var result = await _obService.Update<MobileMenuModel>(model);
                return Ok(new Result(0, "MSG_SUCCESS", JsonSerializer.Serialize(result)));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }

        // DELETE: api/MobileMenu/Delete
        [HttpDelete("Delete")]
        [Permission(MobileMenu.Delete)]
        public async Task<IActionResult> Delete(string prKey)
        {
            Result? except = null;
            try
            {
                await _obService.Delete<MobileMenuModel>([prKey]);
                except = new Result(0, "MSG_SUCCESS", string.Empty);
                return Ok(except);
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }

        // GET: api/MobileMenu/Read
        [HttpGet("Read")]
        public override Task<IActionResult> Read()
        {
            var except = new Result(0, "MSG_SUCCESS", "[]");
            return Task.FromResult<IActionResult>(Ok(except));
        }

        // GET: api/MobileMenu/SysObject
        [HttpGet("SysObject")]
        public override Task<IActionResult> SysObject()
        {
            var except = new Result(0, "MSG_SUCCESS", "{}");
            return Task.FromResult<IActionResult>(Ok(except));
        }

        [HttpGet("GetMenuByUserGroup")]
        public async Task<IActionResult> GetByMenuUserGroup(
            [FromQuery, Required(ErrorMessage = "MSG_USER_GROUP_REQUIRED")] string userGroupId)
        {
            Result? except = null;
            try
            {
                if (string.IsNullOrWhiteSpace(userGroupId))
                    throw new NotImplementedException("MSG_USER_GROUP_INVALID");
                var response = await _obService.GetGroupedMenusByUserGroupAsync(userGroupId);
                return Ok(new Result { Id = 0, Msg="MSG_SUCCESS", Data = response });
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }
    }
}