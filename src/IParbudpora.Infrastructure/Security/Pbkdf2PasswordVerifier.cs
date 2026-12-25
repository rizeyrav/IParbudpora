using System.Globalization;
using System.Security.Cryptography;

using IParbudpora.Application.Auth;

namespace IParbudpora.Infrastructure.Security;

public sealed class Pbkdf2PasswordVerifier : IPasswordVerifier
{
    private const int CurrentIterations = 600_000;
    private const int MinimumIterations = 100_000;
    private const int MaximumIterations = 2_000_000;
    private const int SaltSize = 16;
    private const int HashSize = 32;

    public bool Verify(string passwordHash, string providedPassword)
    {
        if (string.IsNullOrWhiteSpace(passwordHash) || providedPassword is null)
            return false;

        var parts = passwordHash.Split('$');
        if (parts.Length != 5 ||
            parts[0] != "pbkdf2-sha256" ||
            parts[1] != "v1" ||
            !int.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out var iterations) ||
            iterations < MinimumIterations ||
            iterations > MaximumIterations)
        {
            return false;
        }

        try
        {
            var salt = Convert.FromBase64String(parts[3]);
            var expectedHash = Convert.FromBase64String(parts[4]);

            if (salt.Length != SaltSize || expectedHash.Length != HashSize)
                return false;

            var actualHash = Rfc2898DeriveBytes.Pbkdf2(
                providedPassword,
                salt,
                iterations,
                HashAlgorithmName.SHA256,
                HashSize);

            return CryptographicOperations.FixedTimeEquals(expectedHash, actualHash);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    // Gunakan fungsi ini untuk proses pembuatan akun atau reset password.
    // Simpan hasilnya ke auth."user".password_hash, jangan simpan password asli.
    public static string HashPassword(string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(password);

        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            CurrentIterations,
            HashAlgorithmName.SHA256,
            HashSize);

        return string.Join(
            '$',
            "pbkdf2-sha256",
            "v1",
            CurrentIterations.ToString(CultureInfo.InvariantCulture),
            Convert.ToBase64String(salt),
            Convert.ToBase64String(hash));
    }
}