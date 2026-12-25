using IParbudpora.Api.Contracts.Requests;
using IParbudpora.Api.Contracts.Responses;
using Microsoft.AspNetCore.Mvc;
using IParbudpora.Application.Auth;

namespace IParbudpora.Api.Controllers;

[ApiController]
[Route("api/auth/login")]
public sealed class LoginController : ControllerBase
{
    private readonly LoginHandler _loginHandler;
    public LoginController(LoginHandler loginHandler)
    {
        _loginHandler = loginHandler;
    }
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<LoginResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _loginHandler.HandleAsync(new LoginCommand(request.Nip,request.Password),cancellationToken);
            var response = new LoginResponse(
                result.UserId,
                result.PegawaiId,
                result.AccessToken,
                result.ExpiresAtUtc,
                result.SkemaIds
            );

            return Ok(ApiResponse<LoginResponse>.Ok(
                response, "Berhasil Login",
                HttpContext.TraceIdentifier
            ));
        }
        catch(InvalidCredentialsException)
        {
            return Unauthorized(ApiErrorResponse.Create(
                StatusCodes.Status401Unauthorized,
                "Nip atau Password tidak valid",
                HttpContext.TraceIdentifier
            ));
        }
    }
}