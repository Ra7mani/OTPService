using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OTPService.Application.Interfaces;
using OTPService.Application.Settings;
using OTPService.Domain.Entities;

namespace OTPService.Infrastructure.Repositories;


internal sealed class MemoryCacheOtpRepository : IOtpRepository
{
    private readonly IMemoryCache _cache;
    private readonly ILogger<MemoryCacheOtpRepository> _logger;

    public MemoryCacheOtpRepository(IMemoryCache cache, ILogger<MemoryCacheOtpRepository> logger)
    {
        _cache  = cache;
        _logger = logger;
    }

    public Task<OtpEntry?> GetAsync(string identifier, CancellationToken cancellationToken = default)
    {
        var key   = BuildKey(identifier);
        var found = _cache.TryGetValue(key, out OtpEntry? entry);

        // This log line tells you EXACTLY what key is looked up and whether it exists.
        _logger.LogDebug("Cache GET key='{Key}' found={Found}", key, found);

        return Task.FromResult(entry);
    }

    public Task SaveAsync(string identifier, OtpEntry entry, CancellationToken cancellationToken = default)
    {
        var key     = BuildKey(identifier);
        var options = new MemoryCacheEntryOptions
        {
            AbsoluteExpiration = entry.ExpiresAt.AddSeconds(5)
        };

        _cache.Set(key, entry, options);

        _logger.LogDebug("Cache SET key='{Key}' expires={ExpiresAt}", key, entry.ExpiresAt);

        return Task.CompletedTask;
    }

    public Task RemoveAsync(string identifier, CancellationToken cancellationToken = default)
    {
        var key = BuildKey(identifier);
        _cache.Remove(key);

        _logger.LogDebug("Cache REMOVE key='{Key}'", key);

        return Task.CompletedTask;
    }

    private static string BuildKey(string identifier) =>
        $"otp:{identifier.Trim().ToLowerInvariant()}";
}
