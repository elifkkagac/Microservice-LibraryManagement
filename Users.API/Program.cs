using CORE.Authentication.Services;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using Users.APP.Domain;
var builder = WebApplication.CreateBuilder(args);
var key = Environment.GetEnvironmentVariable("LIBRARY_JWT_KEY");
if (string.IsNullOrWhiteSpace(key) || Encoding.UTF8.GetByteCount(key) < 32)
    throw new InvalidOperationException("LIBRARY_JWT_KEY must be at least 32 bytes.");
builder.Services.AddDbContext<DbContext, UsersDb>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString(nameof(UsersDb))));
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(UsersDb).Assembly));
builder.Services.AddScoped<IJwtAuthService, JwtAuthService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
    options.TokenValidationParameters = new TokenValidationParameters
    {
     IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
     ValidIssuer = builder.Configuration["Jwt:Issuer"], ValidAudience = builder.Configuration["Jwt:Audience"],
     ValidateIssuer = true, ValidateAudience = true,
     ValidateIssuerSigningKey = true, ValidateLifetime = true, ClockSkew = TimeSpan.Zero
    });
builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
 c.SwaggerDoc("v1", new OpenApiInfo { Title = "Users API", Version = "v1" });
 c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
 { Name = "Authorization", Type = SecuritySchemeType.ApiKey, In = ParameterLocation.Header,
   Description = "Enter Bearer <token>" });
 c.AddSecurityRequirement(new OpenApiSecurityRequirement
 { { new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }, Array.Empty<string>() } });
});
var app = builder.Build();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
if (args.Contains("--make-admin"))
{
 using var scope = app.Services.CreateScope();
 var db = scope.ServiceProvider.GetRequiredService<DbContext>();
 var username = Environment.GetEnvironmentVariable("LIBRARY_ADMIN_USER");
 if (string.IsNullOrWhiteSpace(username)) throw new Exception("Set LIBRARY_ADMIN_USER and register that account first.");
 var user = db.Set<User>().Include(u => u.UserRoles).SingleOrDefault(u => u.UserName == username);
 if (user == null) throw new Exception("Register the user first.");
 var admin = db.Set<Role>().Single(r => r.Name == "Admin");
 if (!user.UserRoles.Any(ur => ur.RoleId == admin.Id))
 {
  db.Set<UserRole>().Add(new UserRole { UserId = user.Id, RoleId = admin.Id }); db.SaveChanges();
 }
 Console.WriteLine("Admin role granted to " + username);
 return;
}
app.Run();
