using System.ComponentModel.DataAnnotations;
namespace CORE.Authentication.Models
{
    public class JwtRefreshRequest
    {
        [Required] public string Jwt { get; set; }
        [Required] public string RefreshToken { get; set; }
        public string SecurityKey { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
    }
}
