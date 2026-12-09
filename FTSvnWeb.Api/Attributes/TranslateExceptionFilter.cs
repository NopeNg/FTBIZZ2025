using FTSvn.Bussiness.Cache;
using Main.Utilities;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace FTSvnWeb.Api.Attributes
{
    public class TranslateExceptionFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context) { }

        public void OnActionExecuted(ActionExecutedContext executedContext)
        {
            // 1. Kiểm tra nếu action văng Exception và đúng định dạng mã lỗi
            if (executedContext.Exception is Exception ex && !string.IsNullOrEmpty(ex.Message) &&
                (ex.Message.StartsWith("MSG_") || ex.Message.StartsWith("ERR_") || ex.Message.StartsWith("SYS_")))
            {
                ExceptionCache.SetMessage(ex, SysTranslateCache.TranslateSys(ex.Message));
            }
        }
    }
}
