using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using IParbudpora.Api.Configuration;
using IParbudpora.Api.Contracts.Responses;
using IParbudpora.Api.Contracts;


namespace IParbudpora.Api.Controllers;

[ApiController]
[Route("api/Login")]
public class LoginController : ControllerBase
{
    // Koneksi ke database
    private readonly ApplicationOptions _options;

    public LoginController(IOptions<ApplicationOptions> options)
    {
        _options = options.Value;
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