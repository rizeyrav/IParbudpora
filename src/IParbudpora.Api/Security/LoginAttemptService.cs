using System.Security.Cryptography;
using System.Text;
using IParbudpora.Infrastructure.Auth;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace IParbudpora.Api.Security;

public sealed class LoginAttemptService : ILoginAttemptService
{
    private const int MaximumFailures = 5;
    private static readonly TimeSpan FailureWindow = TimeSpan.FromMinutes(15);
    private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

    private readonly IMemoryCache _cache;
    private readonly byte[] _key;
    private readonly object _sync = new();

    public LoginAttemptService(IMemoryCache cache, IOptions<JwtOptions> options)
    {
        _cache = cache;
        _key = Encoding.UTF8.GetBytes(options.Value.SigningKey);
    }

    public TimeSpan GetLockoutDuration(string nip)
    {
        var key = CreateKey(nip);

        lock (_sync)
        {
            if (!_cache.TryGetValue(key, out AttemptState? state) || state is null)
                return TimeSpan.Zero;

            var now = DateTimeOffset.UtcNow;
            if (state.LockoutUntilUtc is { } lockoutUntil)
            {
                if (lockoutUntil > now)
                    return lockoutUntil - now;

                _cache.Remove(key);
                return TimeSpan.Zero;
            }

            if (state.WindowStartedAtUtc + FailureWindow <= now)
                _cache.Remove(key);

            return TimeSpan.Zero;
        }
    }

    public TimeSpan RecordFailure(string nip)
    {
        var key = CreateKey(nip);

        lock (_sync)
        {
            var now = DateTimeOffset.UtcNow;
            if (!_cache.TryGetValue(key, out AttemptState? state) ||
                state is null ||
                state.WindowStartedAtUtc + FailureWindow <= now ||
                (state.LockoutUntilUtc is { } expiredLockout && expiredLockout <= now))
            {
                state = new AttemptState(now);
            }

            if (state.LockoutUntilUtc is { } currentLockout && currentLockout > now)
                return currentLockout - now;

            state.FailureCount++;

            if (state.FailureCount >= MaximumFailures)
                state.LockoutUntilUtc = now + LockoutDuration;

            _cache.Set(
                key,
                state,
                new MemoryCacheEntryOptions
                {
                    AbsoluteExpiration = state.LockoutUntilUtc ?? state.WindowStartedAtUtc + FailureWindow,
                    Size = 1
                });

            return state.LockoutUntilUtc is { } until
                ? until - now
                : TimeSpan.Zero;
        }
    }

    public void Reset(string nip)
    {
        lock (_sync)
            _cache.Remove(CreateKey(nip));
    }

    private string CreateKey(string nip)
    {
        var digest = HMACSHA256.HashData(_key, Encoding.UTF8.GetBytes(nip));
        return $"login-attempt:{Convert.ToHexString(digest)}";
    }

    private sealed class AttemptState(DateTimeOffset windowStartedAtUtc)
    {
        public DateTimeOffset WindowStartedAtUtc { get; } = windowStartedAtUtc;
        public int FailureCount { get; set; }
        public DateTimeOffset? LockoutUntilUtc { get; set; }
    }
}
