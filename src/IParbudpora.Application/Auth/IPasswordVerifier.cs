namespace IParbudpora.Application.Auth;

public interface IPasswordVerifier
{
    string DummyHash { get; }
    bool Verify(string passwordHash, string providedPassword);
}