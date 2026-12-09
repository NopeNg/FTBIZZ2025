using Main.Utilities;
using Share.Mail;
using System.Collections.Concurrent;

namespace FTSvnWeb.Api.Extensions
{
    public static class MailSettingExtensions
    {
        public static MailSettings ToMailSettings(this ConcurrentDictionary<string, object> src)
        {
            MailSettings obj = new MailSettings();

            obj.Host = src.TryGetValue("HRM_MAIN_EMAIL_HOST", out var host) ? host?.ToString() ?? string.Empty : string.Empty;

            obj.Port = src.TryGetValue("HRM_MAIN_EMAIL_PORT", out var port) && int.TryParse(port?.ToString(), out var portVal)
                ? portVal : 0;

            obj.Email = src.TryGetValue("HRM_MAIN_EMAIL", out var email) ? email?.ToString() ?? string.Empty : string.Empty;

            obj.Password = src.TryGetValue("HRM_MAIN_EMAIL_PASSS", out var pass)
                             ? Functions.Decrypt(pass?.ToString() ?? string.Empty)
                             : string.Empty;

            obj.FromEmail = src.TryGetValue("HRM_MAIN_EMAIL_FROM", out var fromEmail) ? fromEmail?.ToString() ?? string.Empty : string.Empty;

            obj.CompanyName = src.TryGetValue("COMPANY_NAME", out var companyName) ? companyName?.ToString() ?? string.Empty : string.Empty;

            obj.TypeSSL = src.TryGetValue("HRM_MAIN_EMAIL_TYPE_SSL", out var typeSsl) ? typeSsl?.ToString() ?? string.Empty : string.Empty;

            obj.CheckSecurityProtocol = src.TryGetValue("HRM_MAIN_EMAIL_CHECK_SECURITY_PROTOCOL", out var checkSecVal)
                ? (checkSecVal?.ToString()?.ToLower() == "1" || checkSecVal?.ToString()?.ToLower() == "true"
                    ? true
                    : (checkSecVal?.ToString()?.ToLower() == "0" || checkSecVal?.ToString()?.ToLower() == "false"
                        ? false
                        : bool.TryParse(checkSecVal?.ToString(), out var checkSecParsed) && checkSecParsed))
                : false;

            obj.Timeout = src.TryGetValue("HRM_MAIN_EMAIL_SENT_TIMEOUT", out var timeout) && int.TryParse(timeout?.ToString(), out var timeoutVal)
                ? timeoutVal : 0;

            obj.EmailTest = src.TryGetValue("HRM_MAIN_EMAIL_TO_TEST_SERVICE", out var emailTest) ? emailTest?.ToString() ?? string.Empty : string.Empty;

            obj.EmailBccSystem = src.TryGetValue("HRM_EMAIL_BCC_SYSTEM", out var bcc) ? bcc?.ToString() ?? string.Empty : string.Empty;

            obj.SkipValidateSsl = src.TryGetValue("IS_SKIP_EMAIL_CERTIFICATEVALIDATION", out var skipSsl)
                ? (skipSsl?.ToString()?.ToLower() == "1" || skipSsl?.ToString()?.ToLower() == "true"
                    ? true
                    : (skipSsl?.ToString()?.ToLower() == "0" || skipSsl?.ToString()?.ToLower() == "false"
                        ? false
                        : bool.TryParse(skipSsl?.ToString(), out var skipSslParsed) && skipSslParsed))
                : false;

            obj.DisableCertificateSsl = src.TryGetValue("IS_DISABLE_EMAIL_SSL_TLS_CERTIFICATE", out var disableCert)
                ? (disableCert?.ToString()?.ToLower() == "1" || disableCert?.ToString()?.ToLower() == "true"
                    ? true
                    : (disableCert?.ToString()?.ToLower() == "0" || disableCert?.ToString()?.ToLower() == "false"
                        ? false
                        : bool.TryParse(disableCert?.ToString(), out var disableCertParsed) && disableCertParsed))
                : false;

            return obj;
        }
    }
}