using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Users.APP.Features.Users;
namespace Users.API.Controllers
{
 [ApiController, Route("api/[controller]")]
 public class UsersController : ControllerBase
 {
  private readonly IMediator _mediator;
  public UsersController(IMediator mediator) { _mediator = mediator; }
  [AllowAnonymous, HttpPost("register")]
  public async Task<IActionResult> Register(UserAddRequest request)
  {
   var result = await _mediator.Send(request);
   return result.IsSuccessful ? Ok(result) : BadRequest(result);
  }
  [Authorize(Roles = "Admin"), HttpGet]
  public async Task<IActionResult> Get()
  {
   var query = await _mediator.Send(new UserQueryRequest());
   return Ok(await query.ToListAsync());
  }
 }
}
