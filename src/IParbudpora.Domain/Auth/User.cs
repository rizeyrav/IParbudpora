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

    // Membangun kembali aggregate dari data yang sudah tersimpan.
    // Dipakai repository saat membaca data dari persistence.
    public static User Reconstitute(
        int id,
        Guid pegawaiId,
        string? passwordHash,
        IEnumerable<int>? skemaIds = null)
    {
        if (id <= 0)
            throw new DomainException("ID user tidak valid.");

        if (pegawaiId == Guid.Empty)
            throw new DomainException("Pegawai harus diisi.");

        var user = new User
        {
            Id = id,
            PegawaiId = pegawaiId,
            // Hash NULL dari data lama tidak boleh membuat autentikasi berhasil.
            PasswordHash = passwordHash ?? string.Empty
        };

        if (skemaIds is not null)
        {
            foreach (var skemaId in skemaIds.Distinct())
                user._skema.Add(new UserSkema(id, skemaId));
        }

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
        if (_skema.All(x => x.SkemaId != skemaId))
            _skema.Add(new UserSkema(Id, skemaId));
    }
}