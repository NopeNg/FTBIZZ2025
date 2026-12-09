using FTSvn.Bussiness.Cache;
using Main.Utilities;
using Share.Bridge;

namespace Main.Extensions
{
    public static class AppBridgeExtensions
    {
        /// <summary>
        /// Kích hoạt toàn bộ các cầu nối tĩnh cho tầng Repository (Translate, Config, v.v.)
        /// </summary>
        public static WebApplication UseBridge(this WebApplication app)
        {
            // 1. Gắn cầu nối cho hệ thống Translate Cache
            AppBridge.TranslateSysFunc = (valId, text) => SysTranslateCache.TranslateSys(valId, text);
            AppBridge.TranslateFunc = (frmId, valId, text) => SysTranslateCache.Translate(frmId, valId, text);

            AppBridge.IsOnlyOneApproverFunc = (jobtranid) => !string.IsNullOrWhiteSpace(jobtranid) && JobTranCache.GetSetting(jobtranid).IsOnlyOneApprover;
            AppBridge.IsCancelFromApprovedFunc = (jobtranid) => !string.IsNullOrWhiteSpace(jobtranid) && JobTranCache.GetSetting(jobtranid).IsCancelFromApproved;
            AppBridge.IsApprovedFromCancelFunc = (jobtranid) => !string.IsNullOrWhiteSpace(jobtranid) && JobTranCache.GetSetting(jobtranid).IsApprovedFromCancel;
            AppBridge.IsUserJTBranchFunc = (jobtranid) => !string.IsNullOrWhiteSpace(jobtranid) && JobTranCache.GetSetting(jobtranid).IsUserJTBranch;

            AppBridge.GetEmployeeNameFunc = (employeeid) => EmployeeViewCache.GetName(employeeid);
            return app;
        }
        public static WebApplication UseException(this WebApplication app)
        {
            AppDomain.CurrentDomain.FirstChanceException += (_, e) =>
            {
                if (e.Exception is Exception ex && !string.IsNullOrEmpty(ex.Message) &&
                (ex.Message.StartsWith("MSG_") || ex.Message.StartsWith("ERR_") || ex.Message.StartsWith("SYS_")))
                {
                    ExceptionCache.SetMessage(ex, SysTranslateCache.TranslateSys(ex.Message));
                }
            };
            return app;
        }
    }
}
