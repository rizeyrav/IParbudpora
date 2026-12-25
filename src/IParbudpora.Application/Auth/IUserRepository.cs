using IParbudpora.Domain.Kepegawaian;
namespace IParbudpora.Application.Auth;

public interface IUserRepository
{
    Task<User?> GetbyNipAsync(Nip nip, CancellationToken cancellationToken=default);
    Task AddAsync(User user, CancellationToken cancellationToken = default);
}