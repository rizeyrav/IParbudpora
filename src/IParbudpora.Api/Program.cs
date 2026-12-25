using IParbudpora.Api.Extensions;
using IParbudpora.Api.Middleware;
using IParbudpora.Application.Auth;
using IParbudpora.Infrastructure.DependencyInjection;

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

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.UseDeveloperExceptionPage();

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();