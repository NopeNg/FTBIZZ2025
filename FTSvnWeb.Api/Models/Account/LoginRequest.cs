using System.ComponentModel.DataAnnotations;

namespace FTSvnWeb.Api.Models.Account
{
    public class LoginRequest
    {
        [Required]
        public string? UserName { get; set; }

        [Required]
        public string? Password { get; set; }
    }
}
