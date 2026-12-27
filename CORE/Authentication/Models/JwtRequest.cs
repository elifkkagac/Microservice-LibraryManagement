using System.ComponentModel.DataAnnotations;
namespace CORE.Authentication.Models
{
    public class JwtRequest
    {
        [Required] public string UserName { get; set; }
        [Required] public string Password { get; set; }
        public string SecurityKey { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
    }
}
