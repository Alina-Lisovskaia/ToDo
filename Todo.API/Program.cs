using ToDo.API.Service.Todo;
using ToDo.API.Service.Categories;
using ToDo.API.Service.Status;
using ToDo.API.Service.User;
using ToDo.API.Service.Jwt;
using ToDo.API.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<ITodoService, TodoService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IStatusService, StatusService>();
builder.Services.AddScoped<ICategoriesService, CategoriesService>();

var jwtKey = Environment.GetEnvironmentVariable("Jwt__Key");
var envPath = Path.Combine(builder.Environment.ContentRootPath, ".env");
if (string.IsNullOrWhiteSpace(jwtKey) && File.Exists(envPath))
{
    const string prefix = "Jwt__Key=";
    var line = File.ReadLines(envPath).FirstOrDefault(line => line.StartsWith(prefix));
    jwtKey = line?[prefix.Length..].Trim();
}

jwtKey ??= builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException("Set Jwt__Key in ToDo.API/.env or in the environment. The key must be at least 32 bytes.");
}

var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
builder.Services.AddSingleton(signingKey);
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = JwtService.TokenIssuer,
            ValidateAudience = true,
            ValidAudience = JwtService.TokenIssuer,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            ClockSkew = TimeSpan.Zero
        };
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = context =>
            {
                if (context.Principal?.Identity is not ClaimsIdentity identity ||
                    !int.TryParse(identity.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int userId) ||
                    userId <= 0)
                {
                    context.Fail("Invalid user ID.");
                    return Task.CompletedTask;
                }

                var users = context.HttpContext.RequestServices.GetRequiredService<IUserService>();
                var role = users.FindRole(userId);
                if (role is not (UserRoles.User or UserRoles.Admin or UserRoles.SuperAdmin))
                {
                    context.Fail("No valid user role.");
                    return Task.CompletedTask;
                }

                foreach (var claim in identity.FindAll(identity.RoleClaimType).ToArray())
                {
                    identity.RemoveClaim(claim);
                }

                identity.AddClaim(new Claim(identity.RoleClaimType, role));
                return Task.CompletedTask;
            }
        };
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var webPath = Path.GetFullPath(Path.Combine(app.Environment.ContentRootPath, "..", "ToDo.Web"));
if (Directory.Exists(webPath))
{
    var webFiles = new PhysicalFileProvider(webPath);
    app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = webFiles });
    app.UseStaticFiles(new StaticFileOptions { FileProvider = webFiles });
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
