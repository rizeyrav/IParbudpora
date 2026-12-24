using IParbudpora.Domain.Kepegawaian;
namespace IParbudpora.Domain.Auth;

public interface IUserRepository
{
    Task<User?> GetbyNipAsync(Nip nip, CancellationToken cancellationToken=default);
    Task AddAsync(User user, CancellationToken cancellationToken = default);
}