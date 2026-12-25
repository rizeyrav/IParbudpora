using IParbudpora.Domain.Auth;
using IParbudpora.Domain.Kepegawaian;

namespace IParbudpora.Application.Auth;

// Kontrak baca user untuk autentikasi. Pembuatan user menjadi use case terpisah.
public interface IUserRepository
{
    Task<User?> GetByNipAsync(
        Nip nip,
        CancellationToken cancellationToken = default);
}