using FTSvn.Bussiness.Cache;
using FTSvn.Bussiness.Service.Asset;
using FTSvn.Data.Entities.Asset;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using Main;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Share.Asset.MT_Ticket;
using Share.Auth;
using Share.Constants;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace FTSvnWeb.Api.Controllers.Asset.Manager
{
    [Authorize]
    [Route("api/maintenance")]
    [ApiController]
    [ApiGroup("EAMS")]
    public class Asm_MT_TicketController : ObjectControllerBase
    {
        private readonly IAsm_AssetService _assetService;
        private readonly IAsm_MT_TicketService _mtService;
        private readonly FTSMain _ftsMain;

        public Asm_MT_TicketController(FTSMain ftsMain, IAsm_AssetService assetService, IAsm_MT_TicketService mtService) : base(ftsMain)
        {
            _ftsMain = ftsMain;
            _assetService = assetService;
            _mtService = mtService;
        }

        [HttpPost("create-mt-ticket")]
        public async Task<IActionResult> CreateMtTicket([FromQuery][Required] string assetId)
        {
            try
            {
                Asm_MT_TicketModel model = new Asm_MT_TicketModel();
                if (string.IsNullOrWhiteSpace(assetId))
                {
                    return BadRequest(new Result { Id = 1, Msg = "MSG_ASSET_ID_REQUIRED" });
                }
                var data = await _assetService.GetAssetsAsync(assetId.Trim());
                if (data == null)
                {
                    return BadRequest(new Result { Id = 1, Msg = "MSG_ASSET_NOT_FOUND" });
                }
                else
                {
                    model.PR_KEY = Guid.NewGuid();
                    model.ASSETS_ID = data.ASSETS_ID;
                    model.ASSETS_NAME = data.ASSETS_NAME;
                    model.JOB_TRAN_STATUS_ID = Job_Tran_Status_Const.DRAFT;
                    model.EMPLOYEE_ID_CHECK = string.Empty;
                    model.EMPLOYEE_ID = string.Empty;
                    model.EMPLOYEE_ID_APPROVED = string.Empty;
                    model.EMPLOYEE_RESPONSIBLE_ID = string.Empty;
                    model.CREATE_DATE = DateTime.Now.Date;
                    model.START_PROCESS_DATE = DateTime.Now.Date;
                    model.COMPLETE_DATE = DateTime.Now.Date;
                    model.PROCESS_NOTE = string.Empty;
                    model.DESCRIPTION = string.Empty;
                    model.EFFORT_HOUR = 0;
                    model.TICKET_DATE = DateTime.Now.Date;
                }
                return Ok(new { Id = 0, Msg = "MSG_GET_ASSET_SUCCESS", Data = model });
            }
            catch (Exception ex)
            {
                return BadRequest(new Result { Id = 1, Msg = ex.Message });
            }
        }

        [HttpGet("list-mt-ticket")]
        public async Task<IActionResult> GetListMtTicket(
            [FromQuery(Name = "type")] string? type, 
            [FromQuery(Name = "assetId")] string? assetId,
            [FromQuery(Name = "month")] int? month,
            [FromQuery(Name = "year")] int? year)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(type))
                    return BadRequest(new Result { Id = 1, Msg = "MSG_TYPE_REQUIRED" });

                if (month.HasValue && (month < 1 || month > 12))
                    return BadRequest(new Result { Id = 1, Msg = "MSG_MONTH_INVALID" });

                var now = DateTime.Now;
                int m = month ?? now.Month;
                int y = year ?? now.Year;

                var data = await _mtService.GetListAsmMtTicket(type.Trim(),m,y);
                return Ok(new { Id = 0, Msg = "MSG_GET_SUCCESS", Data = data ?? new() });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new Result { Id = 1, Msg = "MSG_SYSTEM_ERROR" });
            }
        }

        [HttpPost("update-mt-ticket")]
        public async Task<IActionResult> UpdateItemMtTicket([FromBody] Asm_MT_TicketModel body)
        {
            try
            {
                if (body == null)
                    return BadRequest(new Result { Id = 1, Msg = "MSG_DATA_INVALID" });

                // Cập nhật thì bắt buộc phải có PR_KEY
                if (body.PR_KEY == null || body.PR_KEY == Guid.Empty)
                    return BadRequest(new Result { Id = 1, Msg = "MSG_PR_KEY_REQUIRED" });

                if (string.IsNullOrWhiteSpace(body.ASSETS_ID))
                    return BadRequest(new Result { Id = 1, Msg = "MSG_ASSET_ID_REQUIRED" });

                var result = await _mtService.UpdateTicket(body);

                return Ok(result);
            }
            catch (Exception)
            {
                return StatusCode(500, new Result { Id = 1, Msg = "MSG_SYSTEM_ERROR" });
            }
        }
    }
}
