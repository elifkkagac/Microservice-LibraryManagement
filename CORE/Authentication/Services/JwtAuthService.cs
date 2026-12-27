using CORE.Authentication.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
namespace CORE.Authentication.Services
{
 public class JwtAuthService : IJwtAuthService
 {
  public JwtResponse GetJwtResponse(int userId, string userName, IEnumerable<string> userRoleNames,
    DateTime expiration, string securityKey, string issuer, string audience, string refreshToken)
  {
   var claims = new List<Claim> { new Claim("Id", userId.ToString()), new Claim(ClaimTypes.Name, userName) };
   foreach (var role in userRoleNames) claims.Add(new Claim(ClaimTypes.Role, role));
   var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(securityKey));
   var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
   var jwt = new JwtSecurityToken(issuer, audience, claims, DateTime.UtcNow,
     expiration.ToUniversalTime(), credentials);
   return new JwtResponse { Jwt = "Bearer " + new JwtSecurityTokenHandler().WriteToken(jwt), RefreshToken = refreshToken };
  }
  public string GetRefreshToken() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
  public IEnumerable<Claim> GetClaims(string jwt, string securityKey)
  {
   if (jwt.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)) jwt = jwt.Substring(7);
   var handler = new JwtSecurityTokenHandler();
   var principal = handler.ValidateToken(jwt, new TokenValidationParameters
   {
    ValidateIssuer = false, ValidateAudience = false, ValidateLifetime = false,
    ValidateIssuerSigningKey = true, IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(securityKey)),
    ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 }
   }, out var securityToken);
   if (securityToken is not JwtSecurityToken token || token.Header.Alg != SecurityAlgorithms.HmacSha256) return Array.Empty<Claim>();
   return principal.Claims;
  }
 }
}
