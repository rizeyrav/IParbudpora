using IParbudpora.Application.Auth;
using Microsoft.AspNetCore.Identity;

namespace IParbudpora.Infrastructure.Auth;

public sealed class IdentityPasswordVerifier : IPasswordVerifier
{
    private readonly PasswordHasher<object> _passwordHasher = new();

    public bool Verify(string passwordHash, string providedPassword)
    {
        if (string.IsNullOrWhiteSpace(passwordHash) ||
            string.IsNullOrEmpty(providedPassword))
        {
            return false;
        }

        try
        {
            var result = _passwordHasher.VerifyHashedPassword(
                new object(),
                passwordHash,
                providedPassword);

            return result is PasswordVerificationResult.Success
                or PasswordVerificationResult.SuccessRehashNeeded;
        }
        catch (FormatException)
        {
            return false;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }
}
