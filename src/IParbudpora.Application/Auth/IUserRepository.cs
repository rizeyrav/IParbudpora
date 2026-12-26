using IParbudpora.Domain.Kepegawaian;
using IParbudpora.Domain.Auth;

namespace IParbudpora.Application.Auth;

// Kontrak baca user untuk autentikasi. Pembuatan user menjadi use case terpisah.
public interface IUserRepository
{
    Task<User?> GetByNipAsync(Nip nip, CancellationToken cancellationToken=default);
}