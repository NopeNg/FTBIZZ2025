using System.ComponentModel.DataAnnotations;

namespace FTSvnWeb.Api.Models.Account
{
    public class TokenHeader
    {
        [Required]
        public required string client { get; set; }
        [Required]
        public required string codeVerifier { get; set; }
    }
}
