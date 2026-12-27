using CORE.Authentication.Models;
using CORE.Authentication.Services;
using CORE.Services;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Users.APP.Domain;
namespace Users.APP.Features.Authentication
{
    public class TokenRequest : JwtRequest, IRequest<JwtResponse> { }

    public class TokenHandler : DbService<User>, IRequestHandler<TokenRequest, JwtResponse>
    {
        private readonly IJwtAuthService _jwtAuthService;
        private readonly PasswordHasher<User> _hasher = new();
        public TokenHandler(DbContext db, IJwtAuthService jwtAuthService) : base(db)
        {
            _jwtAuthService = jwtAuthService;
        }
        protected override IQueryable<User> DbQuery() => base.DbQuery()
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role);
        public async Task<JwtResponse> Handle(TokenRequest request, CancellationToken cancellationToken)
        {
            var userEntity = await DbSingleAsync(u => u.UserName == request.UserName &&
                u.StatusId == 1, cancellationToken);
            if (userEntity is null || _hasher.VerifyHashedPassword(userEntity,
                userEntity.Password, request.Password) == PasswordVerificationResult.Failed)
                return null;
            userEntity.RefreshToken = _jwtAuthService.GetRefreshToken();
            userEntity.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(7);
            userEntity.IsOnline = true;
            await DbUpdateAsync(userEntity, cancellationToken);
            return _jwtAuthService.GetJwtResponse(userEntity.Id, userEntity.UserName,
                userEntity.UserRoles.Select(ur => ur.Role.Name),
                DateTime.UtcNow.AddMinutes(5), request.SecurityKey, request.Issuer,
                request.Audience, userEntity.RefreshToken);
        }
    }
}
