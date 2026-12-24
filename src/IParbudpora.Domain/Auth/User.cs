using IParbudpora.Domain.Common.Base;
using IParbudpora.Domain.Common.Exceptions;

namespace IParbudpora.Domain.Auth;

public sealed class User : AggregateRoot<int>
{
    private readonly List<UserSkema> _skema=[];
    private User() { }

    public Guid PegawaiId { get; private set; }
    public string PasswordHash { get; private set; } = string.Empty;

    public IReadOnlyCollection<UserSkema> Skema => _skema.AsReadOnly();
    
    public static User Create(Guid pegawaiId, string passwordHash)
    {
        if(pegawaiId == Guid.Empty)
            throw new DomainException("Pegawai Harus diisi!!!");

        var user = new User {PegawaiId = pegawaiId};
        user.ChangePassword(passwordHash);
        return user;
    }

    public void ChangePassword(string passwordHash)
    {
        if(string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("Password hash Harus diisi!!!");

        PasswordHash = passwordHash;
    }

    public void GrantSkema(int skemaId)
    {
        if(_skema.All(x => x.SkemaId != skemaId))
        _skema.Add(new UserSkema(Id, skemaId));
    }
}