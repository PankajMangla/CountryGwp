using CountryGwp.Domain.Models;

namespace CountryGwp.Domain.Interfaces.Services;

public interface IGwpService
{
    /// <summary>
    /// Average GWP over the configured period per requested LOB, keyed by LOB.
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyDictionary<string, double>> GetAverageGwpAsync(GwpAverageRequest request, CancellationToken cancellationToken);
}
