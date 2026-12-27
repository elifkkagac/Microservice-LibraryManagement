using CORE.Authentication.Models;
using System.Security.Claims;
namespace CORE.Authentication.Services
{
 public interface IJwtAuthService
 {
  JwtResponse GetJwtResponse(int userId, string userName, IEnumerable<string> userRoleNames,
    DateTime expiration, string securityKey, string issuer, string audience, string refreshToken);
  string GetRefreshToken();
  IEnumerable<Claim> GetClaims(string jwt, string securityKey);
 }
}
