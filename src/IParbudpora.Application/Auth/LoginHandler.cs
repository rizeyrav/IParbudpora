using IParbudpora.Domain.Kepegawaian;
using IParbudpora.Application.Auth;

namespace IParbudpora.Application.Auth;

public sealed class LoginHandler{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordVerifier _passwordVerifier;
    private readonly IAccessTokenProvider _accessTokenProvider;

    public LoginHandler(IUserRepository userRepository, IPasswordVerifier passwordVerifier, IAccessTokenProvider accessTokenProvider)
    {
        _userRepository = userRepository;
        _passwordVerifier = passwordVerifier;
        _accessTokenProvider = accessTokenProvider;
    }

    public async Task<LoginResult> HandleAsync(LoginCommand command, CancellationToken cancellationToken=default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var nip = Nip.Create(command.Nip);
        var user = await _userRepository.GetByNipAsync(nip, cancellationToken);

        // Gunakan pesan yang sama untuk NIP yang tidak ditemukan dan password yang salah.
        var isValid = _passwordVerifier.Verify(
        user?.PasswordHash is { Length: > 0 } hash ? hash : _passwordVerifier.DummyHash,
        command.Password);
        if (user is null || !isValid)
        throw new InvalidCredentialsException();

        var accessToken = await _accessTokenProvider.CreateAsync(user, cancellationToken);

        return new LoginResult(
            user.Id,
            user.PegawaiId,
            accessToken.Value,
            accessToken.ExpiresAtUtc,
            user.Skema.Select(item=>item.SkemaId).ToArray()
        );
    }
}
