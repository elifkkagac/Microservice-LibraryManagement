using Library.APP.Domain;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
var builder = WebApplication.CreateBuilder(args);
var key = Environment.GetEnvironmentVariable("LIBRARY_JWT_KEY");
if (string.IsNullOrWhiteSpace(key) || Encoding.UTF8.GetByteCount(key) < 32)
    throw new InvalidOperationException("LIBRARY_JWT_KEY must be at least 32 bytes.");
builder.Services.AddDbContext<DbContext, LibraryDb>(options => options.UseSqlite(
    builder.Configuration.GetConnectionString(nameof(LibraryDb))));
builder.Services.AddMediatR(config => config.RegisterServicesFromAssembly(typeof(LibraryDb).Assembly));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(config =>
{
 config.TokenValidationParameters = new TokenValidationParameters
 {
  IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
  ValidIssuer = "LibraryAPI", ValidAudience = "LibraryClients",
  ValidateIssuer = true, ValidateAudience = true,
  ValidateIssuerSigningKey = true, ValidateLifetime = true, ClockSkew = TimeSpan.Zero
 };
});
builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
 c.SwaggerDoc("v1", new OpenApiInfo { Title = "Library API", Version = "v1" });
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
app.Run();
