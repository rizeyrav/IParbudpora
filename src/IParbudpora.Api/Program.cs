using IParbudpora.Api.Extensions;
using IParbudpora.Application.Auth;
using IParbudpora.Infrastructure.Auth;
using IParbudpora.Infrastructure.DependencyInjection;
using IParbudpora.Api.Middleware;
var builder = WebApplication.CreateBuilder(args);

Console.WriteLine($"Environment: {builder.Environment.EnvironmentName}");
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
Console.WriteLine($"Database Configuration Loaded: {!string.IsNullOrWhiteSpace(connectionString)}");

// Services
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<LoginHandler>();

builder.Services.AddControllers();

builder.Services.AddApplicationConfiguration(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Ujicoba Generate HashPassword
// Console.Write("Masukkan password: ");
// var password = Console.ReadLine();

// if (string.IsNullOrWhiteSpace(password))
//     throw new InvalidOperationException("Password wajib diisi.");

// var hash = Pbkdf2PasswordVerifier.HashPassword(password);

// Console.WriteLine(hash);

var jwt = builder.Configuration
    .GetSection("Authentication:Jwt");

var signingKey = jwt["SigningKey"];
var tokenMinutes = jwt["AccessTokenMinutes"];

Console.WriteLine($"JWT Issuer: {jwt["Issuer"]}");
Console.WriteLine($"JWT Audience: {jwt["Audience"]}");
Console.WriteLine($"JWT SigningKey configured: {!string.IsNullOrWhiteSpace(signingKey)}");
Console.WriteLine($"JWT SigningKey bytes: {System.Text.Encoding.UTF8.GetByteCount(signingKey ?? "")}");
Console.WriteLine($"JWT AccessTokenMinutes: {tokenMinutes}");

var app = builder.Build();

if(app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();