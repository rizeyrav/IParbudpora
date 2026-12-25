using IParbudpora.Domain.Kepegawaian;
using IParbudpora.Domain.Auth;

namespace IParbudpora.Application.Auth;

//  Kontrak akses data pengguna untuk proses autentikasi.
public interface IUserRepository
{
    Task<User?> GetByNipAsync(Nip nip, CancellationToken cancellationToken=default);
    Task AddAsync(User user, CancellationToken cancellationToken = default);
}