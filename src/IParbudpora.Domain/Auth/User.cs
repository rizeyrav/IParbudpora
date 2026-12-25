using IParbudpora.Domain.Common.Base;
using IParbudpora.Domain.Common.Exceptions;

namespace IParbudpora.Domain.Auth;

public sealed class User : AggregateRoot<int>
{
    private readonly List<UserSkema> _skema = [];

    private User() { }

    public Guid PegawaiId { get; private set; }
    public string PasswordHash { get; private set; } = string.Empty;

    public IReadOnlyCollection<UserSkema> Skema => _skema.AsReadOnly();

    public static User Create(Guid pegawaiId, string passwordHash)
    {
        if (pegawaiId == Guid.Empty)
            throw new DomainException("Pegawai harus diisi.");

        var user = new User { PegawaiId = pegawaiId };
        user.ChangePassword(passwordHash);
        return user;
    }

    // Membentuk kembali aggregate dari data persistence tanpa melewati alur pembuatan baru.
    public static User Reconstitute(
        int id,
        Guid pegawaiId,
        string? passwordHash,
        IEnumerable<int> skemaIds)
    {
        if (id <= 0)
            throw new DomainException("User ID tidak valid.");

        if (pegawaiId == Guid.Empty)
            throw new DomainException("Pegawai ID tidak valid.");

        ArgumentNullException.ThrowIfNull(skemaIds);

        var user = new User
        {
            Id = id,
            PegawaiId = pegawaiId,
            PasswordHash = passwordHash ?? string.Empty
        };

        foreach (var skemaId in skemaIds.Distinct())
            user.GrantSkema(skemaId);

        return user;
    }

    public void ChangePassword(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("Password hash harus diisi.");

        PasswordHash = passwordHash;
    }

    public void GrantSkema(int skemaId)
    {
        if (skemaId <= 0)
            throw new DomainException("Skema ID tidak valid.");

        if (_skema.All(x => x.SkemaId != skemaId))
            _skema.Add(new UserSkema(Id, skemaId));
    }
}