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
    public class DmPrHrOrganizationController : ObjectControllerBase
    {
        private readonly IDm_Pr_Hr_OrganizationService _obService;
        private readonly FTSMain _ftsMain;
        public DmPrHrOrganizationController(FTSMain ftsMain, IDm_Pr_Hr_OrganizationService obService): base(ftsMain)
        {
            _ftsMain = ftsMain;
            _obService = obService;
        }
        
    }
}
