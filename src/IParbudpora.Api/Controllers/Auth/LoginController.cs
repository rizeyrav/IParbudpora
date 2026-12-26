using IParbudpora.Api.Contracts.Requests;
using IParbudpora.Api.Contracts.Responses;
using IParbudpora.Api.Security;
using IParbudpora.Application.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace IParbudpora.Api.Controllers;

[ApiController]
[Route("api/auth/login")]
[AllowAnonymous]
public sealed class LoginController : ControllerBase
{
    private readonly LoginHandler _loginHandler;
    private readonly ILoginAttemptService _loginAttempts;

    public LoginController(
        LoginHandler loginHandler,
        ILoginAttemptService loginAttempts)
    {
        _loginHandler = loginHandler;
        _loginAttempts = loginAttempts;
    }

    [HttpPost]
    [EnableRateLimiting("login")]
    [ProducesResponseType(typeof(ApiResponse<LoginResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var lockoutDuration = _loginAttempts.GetLockoutDuration(request.Nip);
        if (lockoutDuration > TimeSpan.Zero)
            return TooManyRequests(lockoutDuration);

        try
        {
            var result = await _loginHandler.HandleAsync(
                new LoginCommand(request.Nip, request.Password),
                cancellationToken);

            _loginAttempts.Reset(request.Nip);

            var response = new LoginResponse(
                result.UserId,
                result.PegawaiId,
                result.AccessToken,
                result.ExpiresAtUtc,
                result.SkemaIds);

            return Ok(ApiResponse<LoginResponse>.Ok(
                response,
                "Berhasil Login",
                HttpContext.TraceIdentifier));
        }
        catch (InvalidCredentialsException)
        {
            var retryAfter = _loginAttempts.RecordFailure(request.Nip);
            if (retryAfter > TimeSpan.Zero)
                return TooManyRequests(retryAfter);

            return Unauthorized(ApiErrorResponse.Create(
                StatusCodes.Status401Unauthorized,
                "NIP atau password tidak valid",
                HttpContext.TraceIdentifier));
        }
    }

    private IActionResult TooManyRequests(TimeSpan retryAfter)
    {
        var seconds = Math.Max(1, (int)Math.Ceiling(retryAfter.TotalSeconds));
        Response.Headers["Retry-After"] = seconds.ToString(
            System.Globalization.CultureInfo.InvariantCulture);

        return StatusCode(
            StatusCodes.Status429TooManyRequests,
            ApiErrorResponse.Create(
                StatusCodes.Status429TooManyRequests,
                "Terlalu banyak percobaan login. Silakan coba kembali nanti.",
                HttpContext.TraceIdentifier));
    }
}