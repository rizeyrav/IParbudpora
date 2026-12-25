namespace IParbudpora.Application.Auth;

/// <summary>
/// Abstraksi verifikasi password. Implementasi hashing berada di Infrastructure.
/// </summary>
public interface IPasswordVerifier
{
    bool Verify(string passwordHash, string providedPassword);
}
