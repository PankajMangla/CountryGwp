namespace CountryGwp.Domain.Configuration;

// Bound from the "Gwp" section of appsettings.json.
public class GwpOptions
{
    public const string SectionName = "Gwp";

    /// <summary>
    /// Path to the CSV, relative to the app base directory.
    /// </summary>
    public required string DataFilePath { get; set; }

    /// <summary>
    /// Averaging window start year, inclusive.
    /// </summary>
    public int StartYear { get; set; }

    /// <summary>
    /// Averaging window end year, both inclusive.
    /// </summary>
    public int EndYear { get; set; }
}
