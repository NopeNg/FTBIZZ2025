using System.ComponentModel.DataAnnotations;

namespace FTSvnWeb.Api.Models.Account
{
    public class TokenRequest
    {
        [Required]
        public string UserId { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
        public string Language { get; set; } = "VN";
    }
}
