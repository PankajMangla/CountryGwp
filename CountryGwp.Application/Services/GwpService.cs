using CountryGwp.Domain.Configuration;
using CountryGwp.Domain.Exceptions;
using CountryGwp.Domain.Interfaces.Repositories;
using CountryGwp.Domain.Interfaces.Services;
using CountryGwp.Domain.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CountryGwp.Application.Services;

public class GwpService : IGwpService
{
    private static readonly TimeSpan CacheLifetime = TimeSpan.FromMinutes(10);

    private readonly IGwpRepository _gwpRepository;
    private readonly IMemoryCache _cache;
    private readonly GwpOptions _options;
    private readonly ILogger<GwpService> _logger;

    public GwpService(
        IGwpRepository repository,
        IMemoryCache cache,
        IOptions<GwpOptions> options,
        ILogger<GwpService> logger)
    {
        _gwpRepository = repository;
        _cache = cache;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<IReadOnlyDictionary<string, double>> GetAverageGwpAsync(
        GwpAverageRequest request,
        CancellationToken cancellationToken = default)
    {
        var country = request.Country.Trim().ToLowerInvariant();
        var lobs = request.Lob
            .Select(l => l.Trim().ToLowerInvariant())
            .Where(l => l.Length > 0)
            .Distinct()
            .ToArray();

        var cacheKey = BuildCacheKey(country, lobs);
        if (_cache.TryGetValue(cacheKey, out IReadOnlyDictionary<string, double>? cached) && cached is not null)
        {
            _logger.LogDebug("Cache hit for {CacheKey}.", cacheKey);
            return cached;
        }

        if (!await _gwpRepository.CountryExistsAsync(country, cancellationToken))
        {
            throw new CountryNotFoundException(country);
        }

        var records = await _gwpRepository.GetRecordsAsync(
            country, lobs, _options.StartYear, _options.EndYear, cancellationToken);

        IReadOnlyDictionary<string, double> averages = records
            .GroupBy(r => r.Lob)
            .ToDictionary(
                g => g.Key,
                g => Math.Round(g.Average(r => r.Gwp), 1),
                StringComparer.OrdinalIgnoreCase);

        _cache.Set(cacheKey, averages, CacheLifetime);
        return averages;
    }

    private string BuildCacheKey(string country, IEnumerable<string> lobs)
    {
        var orderedLobs = string.Join('|', lobs.OrderBy(l => l, StringComparer.Ordinal));
        return $"gwp:{country}:{_options.StartYear}-{_options.EndYear}:{orderedLobs}";
    }
}
