using Microsoft.AspNetCore.Mvc;
using IParbudpora.Application.Common.Abstractions;
using IParbudpora.Api.Contracts.Responses;

[ApiController]
[Route("/login/database")]
public class LoginDatabase : ControllerBase
{
    private readonly IDbConnectionFactory _connectionFactory;

    public LoginDatabase(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

        public async Task<IActionResult>Check(CancellationToken cancellationToken)
    {
        await using var connection = await _connectionFactory.CreateConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT 1";

        var result = await command.ExecuteScalarAsync(cancellationToken);
        var response = ApiResponse<Object>.Ok(
            new
            {
                Database = "Connected",
                Result = result
            },
            "Koneksi Database Berhasil.",
            HttpContext.TraceIdentifier
        );
        return Ok(response);
    }
}