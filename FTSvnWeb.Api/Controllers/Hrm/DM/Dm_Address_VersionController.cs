using FTSvn.Bussiness.Service.Hrm.DM;
using FTSvnWeb.Api.Attributes;
using FTSvnWeb.Api.Controllers.Sys;
using Main;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Share.Auth;

namespace FTSvnWeb.Api.Controllers.Hrm.DM
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    [ApiGroup("HRM")]
    public class Dm_Address_VersionController : ObjectControllerBase
    {
        private readonly IDm_Address_VersionService _obService;
        private readonly FTSMain _ftsMain;
        public Dm_Address_VersionController(FTSMain ftsMain, IDm_Address_VersionService obService) : base(ftsMain)
        {
            _ftsMain = ftsMain;
            _obService = obService;
        }

    }
}
