namespace IParbudpora.Api.Security;

public interface ILoginAttemptService
{
    TimeSpan GetLockOutDuration(string nip);
    TimeSpan RecordFailure(string nip);
    void Reset(string nip);
}