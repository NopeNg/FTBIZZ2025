using FTSvn.Bussiness.Service.Hrm.Hr;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using Main;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Share.Auth;
using Share.Constants;
using static Share.Constants.ApiRoutes;

namespace FTSvnWeb.Api.Controllers.Hrm.Hr.Employee
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    public class Hr_Employee_SignController : ObjectControllerBase
    {
        private readonly IHr_Employee_SignService _signService;

        public Hr_Employee_SignController(
            FTSMain ftsMain,
            IHr_Employee_SignService signService) : base(ftsMain)
        {
            _signService = signService;
        }

        [HttpPost("SaveMySign")]
        //[Permission(Hr_Employee_Sign.SaveMySign)]
        public async Task<IActionResult> SaveMySign([FromQuery] string my_sign_user_id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(my_sign_user_id))
                    return BadRequest(new Result(1, SysErrors.ArgumentInvaid));

                var data = await _signService.SaveSignAsync(my_sign_user_id);
                return Ok(new Result(0, "Success", data));
            }
            catch (Exception ex)
            {
                return BadRequest(new Result(ex));
            }
        }
    }
}
