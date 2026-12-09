using FTSvn.Bussiness.Service.JobTran;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using Main;
using Main.Dtos;
using Main.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Share.Auth;
using Share.Constants;
using Share.Hrm.Hr;
using Share.JobTran;

namespace FTSvnWeb.Api.Controllers.JobTran
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    public class Job_TransactionController : ObjectControllerBase
    {
        private readonly IJob_TransactionService _obService;
        public Job_TransactionController(IJob_TransactionService obService)
            : base()
        {
            _obService = obService;
        }

        [HttpPost("GetTransactionProcess")]
        [Permission(ApiRoutes.Job_Transaction.GetTransactionProcess)]
        public async Task<IActionResult> GetTransactionProcess([FromBody] List<FrKeyRefRequest> requests)
        {
            Result? except = null;
            try
            {
                var listdata = await _obService.GetTransactionProcess(requests);
                return Ok(listdata);
            }
            catch (Exception ex)
            {
                except = new Result(ex);
                return BadRequest(except);
            }
        }
    }
}
