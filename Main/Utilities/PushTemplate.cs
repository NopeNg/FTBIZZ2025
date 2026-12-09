
namespace Main.Utilities
{
    public class PushTemplate
    {
        public string FcmTemplate { get; set; } = string.Empty;
        public string MailTemplate { get; set; } = string.Empty;

        // Helper tạo nhanh cho tiện code
        public static PushTemplate Create(string fcmTemplate, string mailTemplate = null!) => new()
        {
            FcmTemplate = fcmTemplate,
            MailTemplate = mailTemplate
        };
    }
}
