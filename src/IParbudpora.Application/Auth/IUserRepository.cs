using IParbudpora.Domain.Auth;
using IParbudpora.Domain.Kepegawaian;

namespace IParbudpora.Application.Auth;

/// <summary>
/// Kontrak akses data pengguna untuk proses autentikasi.
/// </summary>
public interface IUserRepository
{
    Task<User?> GetByNipAsync(Nip nip, CancellationToken cancellationToken = default);

    Task AddAsync(User user, CancellationToken cancellationToken = default);
}
