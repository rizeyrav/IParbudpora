namespace IParbudpora.Api.Security;

public interface ILoginAttemptService
{
    TimeSpan GetLockoutDuration(string nip);
    TimeSpan RecordFailure(string nip);
    void Reset(string nip);
}
