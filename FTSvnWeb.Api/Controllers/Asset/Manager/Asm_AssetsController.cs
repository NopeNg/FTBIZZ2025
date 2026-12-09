using FTSvn.Bussiness.Service.Asset;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using FTSvnWeb.Api.Models.Sys;
using Main;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Share.Asset;
using Share.Auth;
using Share.Incosaf;
using System.ComponentModel.DataAnnotations;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

namespace FTSvnWeb.Api.Controllers.Asset.Manager
{
    [Authorize]
    [Route("api/eams")]
    [ApiController]
    [ApiGroup("EAMS")]
    public class Asm_AssetsController : ObjectControllerBase
    {
        private readonly IAsm_AssetService _assetService;
        private readonly FTSMain _ftsMain;

        public record Asm_AssetsParam(
           int Page,
           int PageSize,
           string keyword
       );
        public Asm_AssetsController(FTSMain ftsMain, IAsm_AssetService assetService)
            : base(ftsMain)
        {
            _ftsMain = ftsMain;
            _assetService = assetService;
        }
        [HttpPost("GetAssetList")]
        public async Task<IActionResult> GetAssetList([FromBody] Asm_AssetsParam param)
        {
            try
            {
                int skip = (param.Page - 1) * param.PageSize;
                if (skip < 0) skip = 0;
                int take = param.PageSize;
                string keyword = param.keyword;
                var parameters = new Dictionary<string, object>()
                {
                    { "Skip",        skip },
                    { "Take",        take },
                    { "keyword",     keyword },
                };

                var data = await _assetService.GetAllPaging<Asm_AssetsModel>(parameters);
                return Ok(new { Id = 0, Msg = "MSG_GET_ASSET_LIST_SUCCESS", Data = data.Items });
            }
            catch (Exception ex)
            {
                return BadRequest(new Result { Id = 1, Msg = ex.Message });
            }
        }

        [HttpPost("get-assets-info")]
        public async Task<IActionResult> GetAssetInfo([FromQuery][Required] string assetId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(assetId))
                {
                    return BadRequest(new Result { Id = 1, Msg = "MSG_ASSET_ID_REQUIRED" });
                }
                var data = await _assetService.GetAssetsAsync(assetId.Trim());
                if (data == null)
                {
                    return BadRequest(new Result { Id = 1, Msg = "MSG_ASSET_NOT_FOUND" });
                }
                return Ok(new { Id = 0, Msg = "MSG_GET_ASSET_SUCCESS", Data = data });
            }
            catch (Exception ex)
            {
                return BadRequest(new Result { Id = 1, Msg = ex.Message });
            }
        }

        //[HttpPost]
        //[Route("api/UpdateAsNum1")]
        //public async Task<IActionResult> UpdateAsNum1(
        //    [FromForm][Required] string assetId,
        //    [FromForm] decimal? asNum1)
        //{
        //    try
        //    {
        //        if (string.IsNullOrWhiteSpace(assetId))
        //        {
        //            return BadRequest(new Result { Id = 1, Msg = "MSG_ASSET_ID_REQUIRED" });
        //        }
        //        bool isSuccess = await _assetService.UpdateAsNum1Async(assetId.Trim(), asNum1);
        //        if (isSuccess)
        //        {
        //            return Ok(new Result { Id = 0, Msg = "MSG_UPDATE_AS_NUM_1_SUCCESS" });
        //        }
        //        return BadRequest(new Result { Id = 1, Msg = "MSG_UPDATE_FAILED" });
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new Result { Id = 1, Msg = ex.Message });
        //    }
        //}
    }
}
