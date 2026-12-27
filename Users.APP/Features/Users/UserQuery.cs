using CORE.Domain;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Users.APP.Domain;
namespace Users.APP.Features.Users
{
 public class UserQueryRequest : Record, IRequest<IQueryable<UserQueryResponse>> { }
 public class UserQueryResponse : Record
 {
  public string UserName { get; set; }
  public List<string> Roles { get; set; }
 }
 public class UserQueryHandler : DbService<User>, IRequestHandler<UserQueryRequest,IQueryable<UserQueryResponse>>
 {
  public UserQueryHandler(DbContext db) : base(db) { }
  public Task<IQueryable<UserQueryResponse>> Handle(UserQueryRequest request,CancellationToken ct)
   => Task.FromResult(DbQuery().Select(u => new UserQueryResponse
   { Id = u.Id, UserName = u.UserName, Roles = u.UserRoles.Select(r => r.Role.Name).ToList() }));
 }
}
