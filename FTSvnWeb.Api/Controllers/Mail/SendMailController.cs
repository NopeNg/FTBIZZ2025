//using FTSvn.Bussiness.Service.Sys;
//using FTSvnWeb.Api.Attributes;
//using FTSvnWeb.Api.Controllers.Sys;
//using FTSvnWeb.Api.Models.Sys;
//using Main;
//using MapsterMapper;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Extensions.Options;
//using Share.Mail;

//namespace FTSvnWeb.Api.Controllers.HR
//{
//    [Authorize]
//    [Route("api/[controller]")]
//    [ApiController]
//    [ApiGroup("HRM")]
//    public class SendMailController : ObjectControllerBase
//    {
//        private readonly MailSettings _mailSettings;
//        private readonly ILogger<Sys_SendMail> _logger;

//        public record SendMailParam(string To, string Subject, string Body, string Cc = "", string Bcc = "");

//        public SendMailController(FTSMain ftsMain, MailSettings mailSettings, ILogger<Sys_SendMail> logger)
//      : base(ftsMain)
//        {
//            _mailSettings = mailSettings;
//            _logger = logger;
//        }

//        [HttpPost("SendEmail")]
//        public IActionResult SendEmail([FromBody] SendMailParam param)
//        {
//            try
//            {
//                var sender = new Sys_SendMail(_mailSettings);
//                sender.list_to = param.To;
//                sender.list_cc = param.Cc;
//                sender.list_bcc = param.Bcc;
//                sender.subject_mail = param.Subject;
//                sender.htmlBody = param.Body;

//                bool result = sender.Send_Mail(isThrowException: true);
//                if (!result)
//                    return Ok(new Ex(1, "MSG_SEND_MAIL_FAILED"));

//                return Ok(new Ex(0, "MSG_SUCCESS"));
//            }
//            catch (Exception ex)
//            {
//                return BadRequest(new Ex(ex));
//            }
//        }
//    }
//}