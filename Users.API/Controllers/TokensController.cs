using CORE.Authentication.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Users.APP.Features.Authentication;
namespace Users.API.Controllers
{
 [ApiController, Route("api/[controller]")]
 public class TokensController : ControllerBase
 {
  private readonly IMediator _mediator;
  private readonly IConfiguration _configuration;
  public TokensController(IMediator mediator, IConfiguration configuration) { _mediator = mediator; _configuration = configuration; }
  [AllowAnonymous, HttpPost, Route("~/api/Token")]
  public async Task<IActionResult> Token(TokenRequest request)
  {
   request.SecurityKey = Environment.GetEnvironmentVariable("LIBRARY_JWT_KEY");
   request.Issuer = _configuration["Jwt:Issuer"]; request.Audience = _configuration["Jwt:Audience"];
   if (!ModelState.IsValid) return BadRequest(ModelState);
   var result = await _mediator.Send(request);
   return result == null ? Unauthorized("Invalid credentials.") : Ok(result);
  }
  [AllowAnonymous, HttpPost, Route("~/api/RefreshToken")]
  public async Task<IActionResult> RefreshToken(RefreshTokenRequest request)
  {
   request.SecurityKey = Environment.GetEnvironmentVariable("LIBRARY_JWT_KEY");
   request.Issuer = _configuration["Jwt:Issuer"]; request.Audience = _configuration["Jwt:Audience"];
   if (!ModelState.IsValid) return BadRequest(ModelState);
   var result = await _mediator.Send(request);
   return result == null ? Unauthorized("Invalid refresh token.") : Ok(result);
  }
 }
}
