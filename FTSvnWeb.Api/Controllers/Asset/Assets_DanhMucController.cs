using FTSvn.Bussiness.Service.Asset;
using FTSvn.Bussiness.Service.Asset.DanhMuc;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using Main;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Share.Asset;
using Share.Auth;
using static FTSvnWeb.Api.Controllers.Asset.Manager.Asm_AssetsController;

namespace FTSvnWeb.Api.Controllers.Asset
{
    [Authorize]
    [Route("api/eams/danh-muc")]
    [ApiController]
    [ApiGroup("EAMS")]
    public class Assets_DanhMucController: ObjectControllerBase
    {
        private readonly IAsm_Dm_Assets_GroupService _danhmucService;
        private readonly FTSMain _ftsMain;

        public Assets_DanhMucController(FTSMain ftsMain, IAsm_Dm_Assets_GroupService service)
            : base(ftsMain)
        {
            _ftsMain = ftsMain;
            _danhmucService = service;
        }

        [HttpGet("list-asm-group")]
        public async Task<IActionResult> GetListAsmGroup()
        {
            try
            {
                var data = await _danhmucService.GetListGroupAsync();
                return Ok(new { Id = 0, Msg = "MSG_GET_ASSET_LIST_SUCCESS", Data = data });
            }
            catch (Exception ex)
            {
                return BadRequest(new Result { Id = 1, Msg = ex.Message });
            }
        }
    }
}
