namespace IParbudpora.Domain.Auth;

public sealed class UserSkema 
{
    private UserSkema() { }
    internal UserSkema(int userId, int skemaId)
    {
        UserId = userId;
        SkemaId = skemaId;
    }
    public int UserId { get; private set; }
    public int SkemaId { get; private set; }
}