using CountryGwp.Domain.Models;

namespace CountryGwp.Domain.Interfaces.Repositories;

// Hides the data source from the business logic (CSV now, could be SQL/Mongo later).
public interface IGwpRepository
{
    Task<bool> CountryExistsAsync(string country, CancellationToken cancellationToken = default);

    // Records for a country, restricted to the given LOBs and the [startYear, endYear] window.
    Task<IReadOnlyList<GwpRecord>> GetRecordsAsync(
        string country,
        IReadOnlyCollection<string> lobs,
        int startYear,
        int endYear,
        CancellationToken cancellationToken = default);
}
