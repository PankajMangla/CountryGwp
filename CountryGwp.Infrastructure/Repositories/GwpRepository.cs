using System.Globalization;
using CountryGwp.Domain.Configuration;
using CountryGwp.Domain.Interfaces.Repositories;
using CountryGwp.Domain.Models;
using Microsoft.Extensions.Options;

namespace CountryGwp.Infrastructure.Repositories;

/// <summary>
/// The Gwp repository class
/// </summary>
/// <param name="options">The Gwp options</param>
public class GwpRepository(IOptions<GwpOptions> options) : IGwpRepository
{
    private readonly Lazy<Task<IReadOnlyDictionary<string, List<GwpRecord>>>> _data
        = new(() => LoadAsync(ResolvePath(options.Value.DataFilePath)));

    public async Task<bool> CountryExistsAsync(string country, CancellationToken cancellationToken = default)
    {
        var data = await _data.Value;
        return data.ContainsKey(country);
    }

    public async Task<IReadOnlyList<GwpRecord>> GetRecordsAsync(
        string country,
        IReadOnlyCollection<string> lobs,
        int startYear,
        int endYear,
        CancellationToken cancellationToken = default)
    {
        var data = await _data.Value;
        if (!data.TryGetValue(country, out var records))
        {
            return [];
        }

        var wanted = new HashSet<string>(lobs, StringComparer.OrdinalIgnoreCase);

        return records
            .Where(r => wanted.Contains(r.Lob) && r.Year >= startYear && r.Year <= endYear)
            .ToList();
    }

    /// <summary>
    /// Reads and parses the whole CSV once, grouped by country.
    /// </summary>
    /// <param name="path">The file path</param>
    /// <returns></returns>
    /// <exception cref="FileNotFoundException"></exception>
    /// <exception cref="FormatException"></exception>
    private static async Task<IReadOnlyDictionary<string, List<GwpRecord>>> LoadAsync(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException(
                $"GWP data file not found at '{path}'. Check the Gwp:DataFilePath setting.", path);
        }

        var lines = await File.ReadAllLinesAsync(path);

        var map = new Dictionary<string, List<GwpRecord>>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in lines.Skip(1)) // skip header
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var fields = line.Split(',');
            if (fields.Length != 4)
            {
                throw new FormatException($"Malformed CSV row (expected 4 fields): '{line}'.");
            }

            var record = new GwpRecord(
                fields[0].Trim(),
                fields[1].Trim(),
                int.Parse(fields[2], CultureInfo.InvariantCulture),
                double.Parse(fields[3], CultureInfo.InvariantCulture));

            if (!map.TryGetValue(record.Country, out var list))
            {
                list = [];
                map[record.Country] = list;
            }

            list.Add(record);
        }

        return map;
    }

    private static string ResolvePath(string configuredPath)
        => Path.IsPathRooted(configuredPath)
            ? configuredPath
            : Path.Combine(AppContext.BaseDirectory, configuredPath);
}
