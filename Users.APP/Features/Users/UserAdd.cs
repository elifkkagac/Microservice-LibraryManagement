using CORE.Models;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Users.APP.Domain;
using CORE.Services;
using System.ComponentModel.DataAnnotations;
namespace Users.APP.Features.Users
{
 public class UserAddRequest : IRequest<CommandResponse>
 {
  [Required, StringLength(30, MinimumLength = 3)] public string UserName { get; set; }
  [Required, MinLength(6)] public string Password { get; set; }
 }
 public class UserAddHandler : DbService<User>, IRequestHandler<UserAddRequest, CommandResponse>
 {
  private readonly DbContext _db;
  public UserAddHandler(DbContext db) : base(db) { _db = db; }
  public async Task<CommandResponse> Handle(UserAddRequest request, CancellationToken cancellationToken)
  {
   if (await _db.Set<User>().AnyAsync(u => u.UserName == request.UserName, cancellationToken))
    return Error("User already exists!");
   var role = await _db.Set<Role>().SingleAsync(r => r.Name == "User", cancellationToken);
   var entity = new User { UserName = request.UserName.Trim(), RegistrationDate = DateTime.UtcNow, StatusId = 1 };
   entity.Password = new PasswordHasher<User>().HashPassword(entity, request.Password);
   entity.UserRoles.Add(new UserRole { RoleId = role.Id });
   _db.Set<User>().Add(entity);
   await _db.SaveChangesAsync(cancellationToken);
   return Success(entity.Id, "User registered successfully.");
  }
 }
}
