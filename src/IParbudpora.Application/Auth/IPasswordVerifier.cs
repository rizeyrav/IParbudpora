namespace IParbudpora.Application.Auth;

public interface IPasswordVerifier
{
    bool Verify(string passwordHash, string providedPassword);
}