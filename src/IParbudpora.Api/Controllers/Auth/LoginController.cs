using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using IParbudpora.Api.Configuration;
using IParbudpora.Api.Contracts.Responses;
using IParbudpora.Application.Common.Abstractions;
using IParbudpora.Api.Contracts;


namespace IParbudpora.Api.Controllers;

[ApiController]
[Route("api/auth/login")]
public class LoginController : ControllerBase
{
    // Koneksi ke database
    private readonly ApplicationOptions _options;
    private readonly IDbConnectionFactory _connectionFactory;

    public LoginController(IOptions<ApplicationOptions> options)
    {
        _options = options.Value;
    }
    [HttpPost]
    public IActionResult Login(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    [HttpGet]

    public IActionResult Get()
    {
        var data = new
        {
            Status = "Success",
            Application = _options.Name,
            Version = _options.Version
        };

        var response = ApiResponse<object>.Ok(
            data: data,
            message: "Login berhasil.",
            traceId: HttpContext.TraceIdentifier);

        return Ok(response);
    }
}