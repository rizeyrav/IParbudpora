using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;
using IParbudpora.Api.Authorization;
using IParbudpora.Api.Extensions;
using IParbudpora.Api.Middleware;
using IParbudpora.Api.Security;
using IParbudpora.Api.Contracts.Responses;
using IParbudpora.Application.Auth;
using IParbudpora.Infrastructure.Auth;
using IParbudpora.Infrastructure.DependencyInjection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<LoginHandler>();

builder.Services.AddControllers();

builder.Services.AddApplicationConfiguration(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();


var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName)
                                      .Get<JwtOptions>() ?? throw new InvalidOperationException(
                                        $"Konfigurasi {JwtOptions.SectionName} wajib tersedia.");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options=>
                {
                    options.MapInboundClaims = false;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = jwtOptions.Issuer,
                        ValidateAudience = true,
                        ValidAudience = jwtOptions.Audience,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
                        ValidateLifetime = true,
                        RequireExpirationTime = true,
                        ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                        ClockSkew = TimeSpan.FromSeconds(30),
                        NameClaimType = JwtRegisteredClaimNames.Sub,
                        RoleClaimType = ClaimTypes.Role
                    };
                });

builder.Services.AddAuthorization(options=>
{
    var authenticatedPolicy = new AuthorizationPolicyBuilder(
        JwtBearerDefaults.AuthenticationScheme)
        .RequireAuthenticatedUser()
        .Build();
        
    options.DefaultPolicy = authenticatedPolicy;
    options.FallbackPolicy = authenticatedPolicy;
});

builder.Services.AddSingleton<IAuthorizationPolicyProvider, SkemaAuthorizationPolicyProvider>();
builder.Services.AddScoped<IAuthorizationHandler, SkemaAuthorizationHandler>();

builder.Services.AddMemoryCache(options => options.SizeLimit = 10_000);
builder.Services.AddSingleton<ILoginAttemptService, LoginAttemptService>();

builder.Services.AddRateLimiter(options => 
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("login", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));

    options.OnRejected = async (context, cancellationToken) =>
    {
        var httpContext = context.HttpContext;
        if(context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
        httpContext.Response.Headers.RetryAfter =
            ((int)retryAfter.TotalSeconds).ToString(CultureInfo.InvariantCulture);

        await httpContext.Response.WriteAsJsonAsync(
            ApiErrorResponse.Create(
               StatusCodes.Status429TooManyRequests,
               "Terlalu banyak percobaan login, Silakan coba kembali beberapa saat",
               httpContext.TraceIdentifier), 
               cancellationToken);
    };
});

var app = builder.Build();

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseRouting();

app.UseRateLimiter();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();