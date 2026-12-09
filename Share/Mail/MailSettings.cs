using System.Collections.Generic;

namespace Share.Mail
{
    public class MailSettings
    {
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FromEmail { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public bool EnableSsl { get; set; }
        public string TypeSSL { get; set; } = "NONE";
        public bool CheckSecurityProtocol { get; set; }
        public int Timeout { get; set; }
        public string EmailTest { get; set; } = string.Empty;
        public string EmailBccSystem { get; set; } = string.Empty;
        public bool SkipValidateSsl { get; set; }
        public bool DisableCertificateSsl { get; set; }

        public List<MailContent> MailContents { get; set; } = new List<MailContent>();
    }

    public class MailContent
    {
        public string list_to { get; set; } = string.Empty;
        public string list_cc { get; set; } = string.Empty;
        public string list_bcc { get; set; } = string.Empty;
        public string subject_mail { get; set; } = string.Empty;
        public string htmlBody { get; set; } = string.Empty;
        public byte[]? bytesImg { get; set; } = null;
    }
}