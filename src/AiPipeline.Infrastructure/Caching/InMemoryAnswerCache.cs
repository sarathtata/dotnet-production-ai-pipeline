using System.Security.Cryptography;
using System.Text;
using AiPipeline.Core.Abstractions;
using AiPipeline.Core.Contracts;

namespace AiPipeline.Infrastructure.Caching;

public sealed class InMemoryAnswerCache : IAnswerCache
{
    private static readonly TimeSpan DefaultTimeToLive = TimeSpan.FromMinutes(10);

    private readonly Dictionary<string, CacheEntry> _entries = new(StringComparer.Ordinal);
    private readonly TimeSpan _timeToLive;
    private readonly Func<DateTimeOffset> _clock;
    private readonly object _lock = new();
    private long _hits;
    private long _misses;

    public InMemoryAnswerCache(
        TimeSpan? timeToLive = null,
        Func<DateTimeOffset>? clock = null)
    {
        _timeToLive = timeToLive ?? DefaultTimeToLive;
        if (_timeToLive <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(
                nameof(timeToLive),
                "The cache time to live must be greater than zero.");
        }

        _clock = clock ?? (() => DateTimeOffset.UtcNow);
    }

    public bool TryGet(string sanitizedQuestion, out ChatResponse response)
    {
        var key = CreateKey(sanitizedQuestion);
        var now = _clock();

        lock (_lock)
        {
            if (_entries.TryGetValue(key, out var entry))
            {
                if (entry.ExpiresAt > now)
                {
                    _hits++;
                    response = entry.Response;
                    return true;
                }

                _entries.Remove(key);
            }

            _misses++;
            response = null!;
            return false;
        }
    }

    public void Set(string sanitizedQuestion, ChatResponse response)
    {
        ArgumentNullException.ThrowIfNull(response);
        var key = CreateKey(sanitizedQuestion);
        var entry = new CacheEntry(response, _clock().Add(_timeToLive));

        lock (_lock)
        {
            _entries[key] = entry;
        }
    }

    public CacheStats GetStats()
    {
        lock (_lock)
        {
            RemoveExpiredEntries(_clock());
            return new CacheStats(_hits, _misses, _entries.Count);
        }
    }

    private static string CreateKey(string sanitizedQuestion)
    {
        ArgumentNullException.ThrowIfNull(sanitizedQuestion);

        var normalized = string.Join(
            ' ',
            sanitizedQuestion.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
            .ToLowerInvariant();
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(normalized));
        return Convert.ToHexString(hash);
    }

    private void RemoveExpiredEntries(DateTimeOffset now)
    {
        foreach (var key in _entries
            .Where(entry => entry.Value.ExpiresAt <= now)
            .Select(entry => entry.Key)
            .ToArray())
        {
            _entries.Remove(key);
        }
    }

    private sealed record CacheEntry(ChatResponse Response, DateTimeOffset ExpiresAt);
}
