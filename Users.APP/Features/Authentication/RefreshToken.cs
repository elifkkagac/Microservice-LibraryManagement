using CORE.Authentication.Models;
using CORE.Authentication.Services;
using CORE.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Users.APP.Domain;
namespace Users.APP.Features.Authentication
{
    public class RefreshTokenRequest : JwtRefreshRequest, IRequest<JwtResponse> { }

    public class RefreshTokenHandler : DbService<User>,
        IRequestHandler<RefreshTokenRequest, JwtResponse>
    {
        private readonly IJwtAuthService _jwtAuthService;
        public RefreshTokenHandler(DbContext db, IJwtAuthService jwtAuthService) : base(db)
        {
            _jwtAuthService = jwtAuthService;
        }
        protected override IQueryable<User> DbQuery() => base.DbQuery()
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role);
        public async Task<JwtResponse> Handle(RefreshTokenRequest request,
            CancellationToken cancellationToken)
        {
            IEnumerable<System.Security.Claims.Claim> claims;
            try { claims = _jwtAuthService.GetClaims(request.Jwt, request.SecurityKey); }
            catch { return null; }
            if (!int.TryParse(claims?.SingleOrDefault(c => c.Type == "Id")?.Value,
                out int userId)) return null;
            var userEntity = await DbSingleAsync(u => u.Id == userId &&
                u.RefreshToken == request.RefreshToken &&
                u.RefreshTokenExpiresAt >= DateTime.UtcNow && u.StatusId == 1,
                cancellationToken);
            if (userEntity is null) return null;
            userEntity.RefreshToken = _jwtAuthService.GetRefreshToken();
            await DbUpdateAsync(userEntity, cancellationToken);
            return _jwtAuthService.GetJwtResponse(userEntity.Id, userEntity.UserName,
                userEntity.UserRoles.Select(ur => ur.Role.Name),
                DateTime.UtcNow.AddMinutes(5), request.SecurityKey, request.Issuer,
                request.Audience, userEntity.RefreshToken);
        }
    }
}
