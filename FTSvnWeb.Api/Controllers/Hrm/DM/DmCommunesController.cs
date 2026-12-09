using FTSvn.Bussiness.Service.Hrm.DM;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using Main;
using Main.Dtos;
using Main.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Share.Auth;
using Share.Hrm.DM;

namespace FTSvnWeb.Api.Controllers.Hrm.Dm
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    public class DmCommunesController : ObjectControllerBase
    {
        private readonly IDm_CommunesService _obService;
        private readonly FTSMain _ftsMain;
        public DmCommunesController(FTSMain ftsMain, IDm_CommunesService obService): base(ftsMain)
        {
            _ftsMain = ftsMain;
            _obService = obService;
        }

    }
}
