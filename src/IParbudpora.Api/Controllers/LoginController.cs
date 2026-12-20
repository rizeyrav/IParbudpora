using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using IParbudpora.Api.Configuration;

namespace IParbudpora.Api.Controllers;

[ApiController]
[Route("api/Login")]
public class LoginController : ControllerBase
{
    private readonly ApplicationOptions _options;

    public LoginController(IOptions<ApplicationOptions> options)
    {
        _options = options.Value;
    }
    [HttpGet]
    public IActionResult Get()
    {
        return Ok( new
        {
            Status = "Success",
            Application = _options.Name,
            Version = _options.Version
        });
    }
}