namespace IParbudpora.Application.Auth;

/// <summary>
/// Digunakan untuk kredensial yang tidak valid tanpa membedakan NIP dan password.
/// </summary>
public sealed class InvalidCredentialsException : Exception
{
    public InvalidCredentialsException()
        : base("NIP atau password tidak valid.")
    {
    }
}
