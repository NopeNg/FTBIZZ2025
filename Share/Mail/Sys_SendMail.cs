using HtmlAgilityPack;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System.Numerics;
using System.Text.RegularExpressions;

namespace Share.Mail
{
    public class Sys_SendMail
    {
        public static bool Send_Mail(MailSettings settings)
        {
            if (settings == null || settings.MailContents == null || settings.MailContents.Count == 0)
                return false;

            using var smtpClient = new SmtpClient();

            try
            {
                smtpClient.CheckCertificateRevocation = settings.DisableCertificateSsl;

                if (settings.SkipValidateSsl)
                    smtpClient.ServerCertificateValidationCallback = (s, c, h, e) => true;

                if (settings.CheckSecurityProtocol)
                    smtpClient.SslProtocols = System.Security.Authentication.SslProtocols.Tls12;

                switch (settings.TypeSSL)
                {
                    case TypeSecureSocketOptions.SSL:
                        smtpClient.Connect(settings.Host, settings.Port, SecureSocketOptions.SslOnConnect);
                        break;
                    case TypeSecureSocketOptions.STARTTLS:
                        smtpClient.Connect(settings.Host, settings.Port, SecureSocketOptions.StartTls);
                        break;
                    case TypeSecureSocketOptions.STARTTLS_WHEN:
                        smtpClient.Connect(settings.Host, settings.Port, SecureSocketOptions.StartTlsWhenAvailable);
                        break;
                    case TypeSecureSocketOptions.AUTO:
                        smtpClient.Connect(settings.Host, settings.Port, SecureSocketOptions.Auto);
                        break;
                    default:
                        smtpClient.Connect(settings.Host, settings.Port, SecureSocketOptions.None);
                        break;
                }

                string authEmail = string.IsNullOrEmpty(settings.FromEmail) ? settings.Email : settings.FromEmail;
                smtpClient.Authenticate(authEmail, settings.Password);
            }
            catch (Exception)
            {
                // Không connect/auth được thì dừng luôn, gửi tiếp cũng vô nghĩa
                return false;
            }

            bool allSuccess = true;

            foreach (var content in settings.MailContents)
            {
                try
                {
                    if (string.IsNullOrEmpty(content.list_to) || content.list_to.Length < 4 || !content.list_to.Contains("@"))
                    {
                        allSuccess = false;
                        continue;
                    }

                    var message = BuildMessage(settings, content);
                    smtpClient.Send(message);
                }
                catch (Exception)
                {
                    // Lỗi 1 mail thì bỏ qua, gửi tiếp mail khác
                    allSuccess = false;
                    continue;
                }
            }

            try
            {
                smtpClient.Disconnect(true);
            }
            catch (Exception)
            {
                // Bỏ qua lỗi disconnect
            }

            return allSuccess;
        }

        private static MimeMessage BuildMessage(MailSettings settings, MailContent content)
        {
            var message = new MimeMessage();

            // TO
            if (!string.IsNullOrEmpty(settings.EmailTest))
            {
                message.To.Add(new MailboxAddress("FTSHRM TEST SEND EMAIL", settings.EmailTest));
            }
            else
            {
                foreach (string _add_email in content.list_to.Split(';'))
                {
                    string[] arr_mail_name = _add_email.Split('/');
                    if (_add_email.IndexOf('@') > 0)
                    {
                        if (arr_mail_name.Length > 1)
                            message.To.Add(new MailboxAddress(arr_mail_name[1], arr_mail_name[0]));
                        else
                            message.To.Add(new MailboxAddress(arr_mail_name[0], arr_mail_name[0]));
                    }
                }

                // CC
                if (content.list_cc?.Length > 4 && content.list_cc.Contains("@"))
                {
                    foreach (string _add_email in content.list_cc.Split(';'))
                    {
                        string[] arr_mail_name = _add_email.Split('/');
                        if (_add_email.IndexOf('@') > 0)
                        {
                            if (arr_mail_name.Length > 1)
                                message.Cc.Add(new MailboxAddress(arr_mail_name[1], arr_mail_name[0]));
                            else
                                message.Cc.Add(new MailboxAddress(arr_mail_name[0], arr_mail_name[0]));
                        }
                    }
                }

                // BCC
                if (content.list_bcc?.Length > 4 && content.list_bcc.Contains("@"))
                {
                    foreach (string _add_email in content.list_bcc.Split(';'))
                    {
                        string[] arr_mail_name = _add_email.Split('/');
                        if (_add_email.IndexOf('@') > 0)
                        {
                            if (arr_mail_name.Length > 1)
                                message.Bcc.Add(new MailboxAddress(arr_mail_name[1], arr_mail_name[0]));
                            else
                                message.Bcc.Add(new MailboxAddress(arr_mail_name[0], arr_mail_name[0]));
                        }
                    }
                }

                // BCC System
                if (settings.EmailBccSystem?.Length > 4 && settings.EmailBccSystem.Contains("@"))
                {
                    foreach (string _add_email in settings.EmailBccSystem.Split(';'))
                    {
                        string[] arr_mail_name = _add_email.Split('/');
                        if (_add_email.IndexOf('@') > 0)
                        {
                            if (arr_mail_name.Length > 1)
                                message.Bcc.Add(new MailboxAddress(arr_mail_name[1], arr_mail_name[0]));
                            else
                                message.Bcc.Add(new MailboxAddress(arr_mail_name[0], arr_mail_name[0]));
                        }
                    }
                }
            }

            // FROM
            try
            {
                message.From.Add(new MailboxAddress(settings.CompanyName, settings.Email));
            }
            catch
            {
                message.From.Add(new MailboxAddress(settings.CompanyName, settings.FromEmail));
            }

            message.Subject = HtmlLangFilterer.CleanHtmlSubject(content.subject_mail);

            // BODY
            var bodyBuilder = new BodyBuilder { HtmlBody = content.htmlBody };
            if (content.bytesImg != null)
            {
                var image = bodyBuilder.LinkedResources.Add("IMG.JPEG", new MemoryStream(content.bytesImg));
                image.ContentId = "FTSVN_IMG";
            }
            message.Body = bodyBuilder.ToMessageBody();

            return message;
        }
    }

    public static class TypeSecureSocketOptions
    {
        public const string SSL = "SSL";
        public const string STARTTLS = "STARTTLS";
        public const string STARTTLS_WHEN = "STARTTLS_WHEN";
        public const string AUTO = "AUTO";
        public const string NONE = "NONE";
    }

    public class HtmlLangFilterer
    {
        public static string CleanHtmlSubject(string htmlSubject)
        {
            if (string.IsNullOrWhiteSpace(htmlSubject))
                return htmlSubject;
            var doc = new HtmlDocument();
            doc.LoadHtml(htmlSubject);
            string text = HtmlEntity.DeEntitize(doc.DocumentNode.InnerText);
            text = text.Replace("\r", " ").Replace("\n", " ").Replace("\t", " ");
            text = Regex.Replace(text, @"\s{2,}", " ");
            return text.Trim();
        }
    }
}